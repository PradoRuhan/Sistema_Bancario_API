using Sistema_Bancario_API.Data;
using Sistema_Bancario_API.DTOs;
using Sistema_Bancario_API.Exceptions;
using Sistema_Bancario_API.Models;
using Sistema_Bancario_API.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Sistema_Bancario_API.Services;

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
            throw new InvalidOperationException(
                $"Já existe uma conta cadastrada com o número {dto.NumeroConta}.");

        var cliente = await _repository.ObterClientePorIdAsync(dto.ClienteId)
            ?? throw new InvalidOperationException(
                $"Cliente ID {dto.ClienteId} não encontrado.");

        if (!cliente.Ativo)
            throw new InvalidOperationException("O cliente está inativo.");

        var tipoConta = await _repository.ObterTipoContaPorIdAsync(dto.TipoContaId)
            ?? throw new InvalidOperationException(
                $"Tipo de conta ID {dto.TipoContaId} inválido.");

        var novaConta = new ContaBancaria
        {
            NumeroConta = dto.NumeroConta,
            ClienteId = cliente.ClienteId,
            TipoContaId = tipoConta.TipoContaId,
            Saldo = dto.DepositoInicial,
            LimiteEspecial = tipoConta.LimiteEspecialPadrao,
            Status = "ATIVA",
            DataAbertura = DateTime.Now
        };

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        try
        {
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

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

        var contaCriada =
            await _repository.ObterPorIdAsync(novaConta.ContaId);

        return MapearParaResponse(contaCriada!);
    }

    public async Task<ContaResponseDTO> AtualizarContaAsync(
        ulong id, AtualizarContaDTO dto)
    {
        var conta = await _repository.ObterPorIdAsync(id)
            ?? throw new ContaNaoEncontradaException(
                $"Conta com ID {id} não encontrada.");

        if (dto.Status == "ENCERRADA" && conta.Saldo != 0)
            throw new InvalidOperationException(
                "Não é possível encerrar uma conta com saldo diferente de zero.");

        if (conta.Saldo + dto.LimiteEspecial < 0)
            throw new InvalidOperationException(
                "O novo limite especial não pode ser inferior ao valor já utilizado.");

        conta.Status = dto.Status;
        conta.LimiteEspecial = dto.LimiteEspecial;

        await _repository.SalvarAlteracoesAsync();

        return MapearParaResponse(conta);
    }

    public async Task ExcluirContaAsync(ulong id)
    {
        var conta = await _repository.ObterPorIdAsync(id)
            ?? throw new ContaNaoEncontradaException(
                $"Conta com ID {id} não encontrada.");

        if (conta.Saldo != 0)
            throw new InvalidOperationException(
                "Não é possível excluir uma conta com saldo diferente de zero.");

        bool possuiMovimentacoes =
            await _context.Movimentacoes.AnyAsync(m => m.ContaId == id);

        bool possuiTransferencias =
            await _context.Transferencias.AnyAsync(t =>
                t.ContaOrigemId == id || t.ContaDestinoId == id);

        bool possuiEmprestimos =
            await _context.Emprestimos.AnyAsync(e => e.ContaId == id);

        if (possuiMovimentacoes ||
            possuiTransferencias ||
            possuiEmprestimos)
        {
            throw new InvalidOperationException(
                "Não é possível excluir uma conta com histórico financeiro.");
        }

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

        conta.Saldo -= dto.Valor;
        await _repository.AdicionarMovimentacaoAsync(new Movimentacao
        {
            ContaId = conta.ContaId,
            Tipo = "SAQUE",
            Valor = dto.Valor,
            SaldoApos = conta.Saldo,
            Descricao = string.IsNullOrWhiteSpace(dto.Descricao) ? "Saque via API" : dto.Descricao
        });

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

        var contaOrigem = await _repository.ObterPorIdAsync(dto.ContaOrigemId)
            ?? throw new ContaNaoEncontradaException($"Conta de origem ID {dto.ContaOrigemId} não encontrada.");

        var contaDestino = await _repository.ObterPorIdAsync(dto.ContaDestinoId)
            ?? throw new ContaNaoEncontradaException($"Conta de destino ID {dto.ContaDestinoId} não encontrada.");

        ValidarContaAtiva(contaOrigem);
        ValidarContaAtiva(contaDestino);

        decimal saldoDisponivel = contaOrigem.Saldo + contaOrigem.LimiteEspecial;
        if (saldoDisponivel < dto.Valor)
        {
            throw new SaldoInsuficienteException(
                $"Saldo insuficiente para transferência. Disponível: R$ {saldoDisponivel:F2}.");
        }

        await using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            contaOrigem.Saldo -= dto.Valor;
            contaDestino.Saldo += dto.Valor;

            string descricao = string.IsNullOrWhiteSpace(dto.Descricao)
                ? $"Transferência de {contaOrigem.NumeroConta} para {contaDestino.NumeroConta}"
                : dto.Descricao;

            await _repository.AdicionarTransferenciaAsync(new Transferencia
            {
                ContaOrigemId = contaOrigem.ContaId,
                ContaDestinoId = contaDestino.ContaId,
                Valor = dto.Valor,
                Status = "CONCLUIDA",
                Descricao = descricao,
                DataTransferencia = DateTime.Now
            });

            await _repository.AdicionarMovimentacaoAsync(new Movimentacao
            {
                ContaId = contaOrigem.ContaId,
                Tipo = "TRANSFERENCIA_SAIDA",
                Valor = dto.Valor,
                SaldoApos = contaOrigem.Saldo,
                Descricao = descricao
            });

            await _repository.AdicionarMovimentacaoAsync(new Movimentacao
            {
                ContaId = contaDestino.ContaId,
                Tipo = "TRANSFERENCIA_ENTRADA",
                Valor = dto.Valor,
                SaldoApos = contaDestino.Saldo,
                Descricao = descricao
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
            ?? throw new ContaNaoEncontradaException(
                $"Conta com ID {contaId} não encontrada.");

        ValidarContaAtiva(conta);

        decimal taxa = conta.TipoConta?.TaxaRendimentoMensal ?? 0.00m;

        if (taxa <= 0)
            throw new InvalidOperationException(
                "Este tipo de conta não possui rendimento mensal.");

        if (conta.Saldo <= 0)
            throw new InvalidOperationException(
                "Não é possível aplicar rendimento sobre saldo zerado ou negativo.");

        var movimentacoes =
            await _repository.ObterMovimentacoesPorContaAsync(contaId);

        var agora = DateTime.Now;

        bool rendimentoJaAplicado = movimentacoes.Any(m =>
            m.Tipo == "RENDIMENTO" &&
            m.DataMovimentacao.Month == agora.Month &&
            m.DataMovimentacao.Year == agora.Year);

        if (rendimentoJaAplicado)
            throw new InvalidOperationException(
                "O rendimento desta conta já foi aplicado neste mês.");

        decimal rendimento = Math.Round(
            conta.Saldo * (taxa / 100m),
            2,
            MidpointRounding.AwayFromZero);

        if (rendimento <= 0)
            throw new InvalidOperationException(
                "O rendimento calculado é inferior a R$ 0,01.");

        conta.Saldo += rendimento;

        await _repository.AdicionarMovimentacaoAsync(new Movimentacao
        {
            ContaId = conta.ContaId,
            Tipo = "RENDIMENTO",
            Valor = rendimento,
            SaldoApos = conta.Saldo,
            Descricao = $"Rendimento mensal ({taxa:F2}%)",
            DataMovimentacao = agora
        });

        await _repository.SalvarAlteracoesAsync();

        return MapearParaResponse(conta);
    }

    public async Task<List<MovimentacaoResponseDTO>> ObterExtratoAsync(ulong contaId)
    {
        _ = await _repository.ObterPorIdAsync(contaId)
            ?? throw new ContaNaoEncontradaException($"Conta com ID {contaId} não encontrada.");

        var movimentacoes = await _repository.ObterMovimentacoesPorContaAsync(contaId);

        return movimentacoes.Select(m => new MovimentacaoResponseDTO
        {
            MovimentacaoId = m.MovimentacaoId,
            ContaId = m.ContaId,
            Tipo = m.Tipo,
            Valor = m.Valor,
            SaldoApos = m.SaldoApos,
            Descricao = m.Descricao,
            DataMovimentacao = m.DataMovimentacao
        }).ToList();
    }

    private static void ValidarContaAtiva(ContaBancaria conta)
    {
        if (conta.Status != "ATIVA")
            throw new InvalidOperationException($"Operação não permitida: a conta {conta.NumeroConta} está com status {conta.Status}.");
    }

    private static ContaResponseDTO MapearParaResponse(ContaBancaria conta)
    {
        return new ContaResponseDTO
        {
            ContaId = conta.ContaId,
            NumeroConta = conta.NumeroConta,
            ClienteId = conta.ClienteId,
            NomeTitular = conta.Cliente?.Nome ?? string.Empty,
            TipoContaId = conta.TipoContaId,
            TipoConta = conta.TipoConta?.Nome ?? string.Empty,
            TarifaSaque = conta.TipoConta?.TarifaSaque ?? 0.00m,
            Saldo = conta.Saldo,
            LimiteEspecial = conta.LimiteEspecial,
            Status = conta.Status,
            DataAbertura = conta.DataAbertura
        };
    }
}