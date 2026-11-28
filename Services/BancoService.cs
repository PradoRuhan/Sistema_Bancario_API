using DesafioBanco.Data;
using DesafioBanco.DTOs;
using DesafioBanco.Exceptions;
using DesafioBanco.Models;
using DesafioBanco.Repositories;

namespace DesafioBanco.Services;

public class BancoService : IBancoService
{
    private readonly IContaRepository _repository;
    private readonly AppDbContext _context;

    public BancoService(IContaRepository repository, AppDbContext context)
    {
        _repository = repository;
        _context = context;
    }

    public async Task<List<ContaResponseDTO>> ListarContasAsync()
    {
        var contas = await _repository.ObterTodasAsync();
        return contas.Select(MapearParaResponse).ToList();
    }

    public async Task<ContaResponseDTO> BuscarContaPorIdAsync(ulong id)
    {
        var conta = await _repository.ObterPorIdAsync(id)
            ?? throw new ContaNaoEncontradaException($"Conta com ID {id} não encontrada.");

        return MapearParaResponse(conta);
    }

    public async Task<List<ContaResponseDTO>> ListarContasDoClienteAsync(ulong clienteId)
    {
        var contas = await _repository.ObterPorClienteIdAsync(clienteId);
        return contas.Select(MapearParaResponse).ToList();
    }

    public async Task<ContaResponseDTO> CriarContaAsync(CriarContaDTO dto)
    {
        if (await _repository.NumeroContaExisteAsync(dto.NumeroConta))
            throw new InvalidOperationException($"Já existe uma conta cadastrada com o número {dto.NumeroConta}.");

        var cliente = await _repository.ObterClientePorIdAsync(dto.ClienteId)
            ?? throw new InvalidOperationException($"Cliente ID {dto.ClienteId} não encontrado.");

        var tipoConta = await _repository.ObterTipoContaPorIdAsync(dto.TipoContaId)
            ?? throw new InvalidOperationException($"Tipo de conta ID {dto.TipoContaId} inválido.");

        var novaConta = new ContaBancaria
        {
            NumeroConta = dto.NumeroConta,
            ClienteId = dto.ClienteId,
            TipoContaId = dto.TipoContaId,
            Saldo = dto.DepositoInicial,
            LimiteEspecial = tipoConta.LimiteEspecialPadrao, // Herda limite padrão do tipo (ex: 5000 na Empresarial)
            Status = "ATIVA",
            DataAbertura = DateTime.Now
        };

        await _repository.AdicionarContaAsync(novaConta);
        await _repository.SalvarAlteracoesAsync();

        if (dto.DepositoInicial > 0)
        {
            await _repository.AdicionarMovimentacaoAsync(new Movimentacao
            {
                ContaId = novaConta.ContaId,
                Tipo = "DEPOSITO",
                Valor = dto.DepositoInicial,
                SaldoApos = novaConta.Saldo,
                Descricao = "Depósito inicial na abertura da conta"
            });
            await _repository.SalvarAlteracoesAsync();
        }

        var contaCriada = await _repository.ObterPorIdAsync(novaConta.ContaId);
        return MapearParaResponse(contaCriada!);
    }

    public async Task<ContaResponseDTO> AtualizarContaAsync(ulong id, AtualizarContaDTO dto)
    {
        var conta = await _repository.ObterPorIdAsync(id)
            ?? throw new ContaNaoEncontradaException($"Conta com ID {id} não encontrada.");

        if (dto.Status == "ENCERRADA" && conta.Saldo != 0)
            throw new InvalidOperationException("Não é possível encerrar uma conta com saldo diferente de zero.");

        conta.Status = dto.Status;
        conta.LimiteEspecial = dto.LimiteEspecial;

        await _repository.SalvarAlteracoesAsync();
        return MapearParaResponse(conta);
    }

    public async Task ExcluirContaAsync(ulong id)
    {
        var conta = await _repository.ObterPorIdAsync(id)
            ?? throw new ContaNaoEncontradaException($"Conta com ID {id} não encontrada.");

        var movimentacoes = await _repository.ObterMovimentacoesPorContaAsync(id);
        if (movimentacoes.Any())
            throw new InvalidOperationException(
                "Não é possível excluir uma conta que já possui histórico de movimentações. Altere o status para ENCERRADA via PUT.");

        await _repository.RemoverContaAsync(conta);
    }

    public async Task<ContaResponseDTO> DepositarAsync(ulong contaId, OperacaoValorDTO dto)
    {
        var conta = await _repository.ObterPorIdAsync(contaId)
            ?? throw new ContaNaoEncontradaException($"Conta com ID {contaId} não encontrada.");

        ValidarContaAtiva(conta);

        conta.Saldo += dto.Valor;

        await _repository.AdicionarMovimentacaoAsync(new Movimentacao
        {
            ContaId = conta.ContaId,
            Tipo = "DEPOSITO",
            Valor = dto.Valor,
            SaldoApos = conta.Saldo,
            Descricao = string.IsNullOrWhiteSpace(dto.Descricao) ? "Depósito via API" : dto.Descricao
        });

        await _repository.SalvarAlteracoesAsync();
        return MapearParaResponse(conta);
    }

    public async Task<ContaResponseDTO> SacarAsync(ulong contaId, OperacaoValorDTO dto)
    {
        var conta = await _repository.ObterPorIdAsync(contaId)
            ?? throw new ContaNaoEncontradaException($"Conta com ID {contaId} não encontrada.");

        ValidarContaAtiva(conta);

        decimal tarifa = conta.TipoConta?.TarifaSaque ?? 0.00m;
        decimal totalDebito = dto.Valor + tarifa;
        decimal saldoDisponivel = conta.Saldo + conta.LimiteEspecial;

        if (saldoDisponivel < totalDebito)
        {
            throw new SaldoInsuficienteException(
                $"Saldo insuficiente. Disponível: R$ {saldoDisponivel:F2}. Necessário (saque + tarifa de R$ {tarifa:F2}): R$ {totalDebito:F2}.");
        }

        // 1. Debita o valor do saque e registra a movimentação
        conta.Saldo -= dto.Valor;
        await _repository.AdicionarMovimentacaoAsync(new Movimentacao
        {
            ContaId = conta.ContaId,
            Tipo = "SAQUE",
            Valor = dto.Valor,
            SaldoApos = conta.Saldo,
            Descricao = string.IsNullOrWhiteSpace(dto.Descricao) ? "Saque via API" : dto.Descricao
        });

        // 2. Se o tipo de conta cobrar tarifa de saque, debita e registra separadamente
        if (tarifa > 0)
        {
            conta.Saldo -= tarifa;
            await _repository.AdicionarMovimentacaoAsync(new Movimentacao
            {
                ContaId = conta.ContaId,
                Tipo = "TARIFA",
                Valor = tarifa,
                SaldoApos = conta.Saldo,
                Descricao = $"Tarifa de saque ({conta.TipoConta?.Nome})"
            });
        }

        await _repository.SalvarAlteracoesAsync();
        return MapearParaResponse(conta);
    }

    public async Task TransferirAsync(TransferenciaDTO dto)
    {
        if (dto.ContaOrigemId == dto.ContaDestinoId)
            throw new InvalidOperationException("A conta de origem e a conta de destino não podem ser iguais.");

        var origem = await _repository.ObterPorIdAsync(dto.ContaOrigemId)
            ?? throw new ContaNaoEncontradaException($"Conta de origem ID {dto.ContaOrigemId} não encontrada.");

        var destino = await _repository.ObterPorIdAsync(dto.ContaDestinoId)
            ?? throw new ContaNaoEncontradaException($"Conta de destino ID {dto.ContaDestinoId} não encontrada.");

        ValidarContaAtiva(origem);
        ValidarContaAtiva(destino);

        decimal saldoDisponivelOrigem = origem.Saldo + origem.LimiteEspecial;
        if (saldoDisponivelOrigem < dto.Valor)
        {
            throw new SaldoInsuficienteException(
                $"Saldo insuficiente na conta de origem. Disponível: R$ {saldoDisponivelOrigem:F2}.");
        }

        // Transação atômica: ou tudo grava no MySQL, ou nada é alterado
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            origem.Saldo -= dto.Valor;
            destino.Saldo += dto.Valor;

            string desc = string.IsNullOrWhiteSpace(dto.Descricao)
                ? $"Transferência entre contas ({origem.NumeroConta} -> {destino.NumeroConta})"
                : dto.Descricao;

            await _repository.AdicionarTransferenciaAsync(new Transferencia
            {
                ContaOrigemId = origem.ContaId,
                ContaDestinoId = destino.ContaId,
                Valor = dto.Valor,
                Status = "CONCLUIDA",
                Descricao = desc
            });

            await _repository.AdicionarMovimentacaoAsync(new Movimentacao
            {
                ContaId = origem.ContaId,
                Tipo = "TRANSFERENCIA_SAIDA",
                Valor = dto.Valor,
                SaldoApos = origem.Saldo,
                Descricao = $"Transferência enviada para conta {destino.NumeroConta}"
            });

            await _repository.AdicionarMovimentacaoAsync(new Movimentacao
            {
                ContaId = destino.ContaId,
                Tipo = "TRANSFERENCIA_ENTRADA",
                Valor = dto.Valor,
                SaldoApos = destino.Saldo,
                Descricao = $"Transferência recebida da conta {origem.NumeroConta}"
            });

            await _repository.SalvarAlteracoesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<ContaResponseDTO> AplicarRendimentoAsync(ulong contaId)
    {
        var conta = await _repository.ObterPorIdAsync(contaId)
            ?? throw new ContaNaoEncontradaException($"Conta com ID {contaId} não encontrada.");

        ValidarContaAtiva(conta);

        decimal taxa = conta.TipoConta?.TaxaRendimentoMensal ?? 0.00m;
        if (taxa <= 0)
            throw new InvalidOperationException("Este tipo de conta não possui taxa de rendimento configurada.");

        if (conta.Saldo <= 0)
            throw new InvalidOperationException("Não há saldo positivo para aplicar rendimento.");

        decimal valorRendimento = Math.Round(conta.Saldo * (taxa / 100m), 2);
        conta.Saldo += valorRendimento;

        await _repository.AdicionarMovimentacaoAsync(new Movimentacao
        {
            ContaId = conta.ContaId,
            Tipo = "RENDIMENTO",
            Valor = valorRendimento,
            SaldoApos = conta.Saldo,
            Descricao = $"Rendimento mensal ({taxa}%)"
        });

        await _repository.SalvarAlteracoesAsync();
        return MapearParaResponse(conta);
    }

    public async Task<List<Movimentacao>> ObterExtratoAsync(ulong contaId)
    {
        _ = await _repository.ObterPorIdAsync(contaId)
            ?? throw new ContaNaoEncontradaException($"Conta com ID {contaId} não encontrada.");

        return await _repository.ObterMovimentacoesPorContaAsync(contaId);
    }

    private static void ValidarContaAtiva(ContaBancaria conta)
    {
        if (conta.Status != "ATIVA")
            throw new InvalidOperationException($"Operação negada: a conta {conta.NumeroConta} está {conta.Status}.");
    }

    private static ContaResponseDTO MapearParaResponse(ContaBancaria c)
    {
        return new ContaResponseDTO
        {
            ContaId = c.ContaId,
            NumeroConta = c.NumeroConta,
            ClienteId = c.ClienteId,
            NomeTitular = c.Cliente?.Nome ?? "Titular não carregado",
            TipoContaId = c.TipoContaId,
            TipoConta = c.TipoConta?.Nome ?? "Tipo não carregado",
            TarifaSaque = c.TipoConta?.TarifaSaque ?? 0m,
            Saldo = c.Saldo,
            LimiteEspecial = c.LimiteEspecial,
            Status = c.Status,
            DataAbertura = c.DataAbertura
        };
    }
}