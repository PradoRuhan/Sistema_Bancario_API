using Sistema_Bancario_API.Models;

namespace Sistema_Bancario_API.Repositories;

public interface IContaRepository
{
    Task<List<ContaBancaria>> ObterTodasAsync();
    Task<ContaBancaria?> ObterPorIdAsync(ulong id);
    Task<ContaBancaria?> ObterPorNumeroAsync(string numeroConta);
    Task<List<ContaBancaria>> ObterPorClienteIdAsync(ulong clienteId);
    Task<bool> NumeroContaExisteAsync(string numeroConta);
    Task<TipoConta?> ObterTipoContaPorIdAsync(ushort tipoContaId);
    Task<Cliente?> ObterClientePorIdAsync(ulong clienteId);
    Task<Cliente?> ObterClientePorEmailECpfAsync(string email, string cpf);
    Task<List<Cliente>> ObterTodosClientesAsync();
    Task<List<TipoConta>> ObterTodosTiposContaAsync();
    Task<List<Movimentacao>> ObterMovimentacoesPorContaAsync(ulong contaId);
    Task AdicionarContaAsync(ContaBancaria conta);
    Task AdicionarMovimentacaoAsync(Movimentacao movimentacao);
    Task AdicionarTransferenciaAsync(Transferencia transferencia);
    Task SalvarAlteracoesAsync();
    Task RemoverContaAsync(ContaBancaria conta);
}