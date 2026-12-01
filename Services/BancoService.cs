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
            Tipo =