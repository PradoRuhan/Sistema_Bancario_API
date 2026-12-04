using Sistema_Bancario_API.Data;
using Sistema_Bancario_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Sistema_Bancario_API.Repositories;

public class ContaRepository : IContaRepository
{
    private readonly AppDbContext _context;

    public ContaRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Cliente?> ObterClientePorEmailECpfAsync(string email, string cpf)
    {
        return await _context.Clientes
            .FirstOrDefaultAsync(c => c.Email == email && c.Cpf == cpf && c.Ativo);
    }

    public async Task<List<ContaBancaria>> ObterTodasAsync()
    {
        // Include carrega os dados relacionados (JOIN automático no MySQL)
        return await _context.ContasBancarias
            .Include(c => c.Cliente)
            .Include(c => c.TipoConta)
            .OrderBy(c => c.ContaId)
            .ToListAsync();
    }

    public async Task<ContaBancaria?> ObterPorIdAsync(ulong id)
    {
        return await _context.ContasBancarias
            .Include(c => c.Cliente)
            .Include(c => c.TipoConta)
            .FirstOrDefaultAsync(c => c.ContaId == id);
    }

    public async Task<ContaBancaria?> ObterPorNumeroAsync(string numeroConta)
    {
        return await _context.ContasBancarias
            .Include(c => c.Cliente)
            .Include(c => c.TipoConta)
            .FirstOrDefaultAsync(c => c.NumeroConta == numeroConta);
    }

    public async Task<List<ContaBancaria>> ObterPorClienteIdAsync(ulong clienteId)
    {
        return await _context.ContasBancarias
            .Include(c => c.Cliente)
            .Include(c => c.TipoConta)
            .Where(c => c.ClienteId == clienteId)
            .ToListAsync();
    }

    public async Task<bool> NumeroContaExisteAsync(string numeroConta)
    {
        return await _context.ContasBancarias.AnyAsync(c => c.NumeroConta == numeroConta);
    }

    public async Task<TipoConta?> ObterTipoContaPorIdAsync(ushort tipoContaId)
    {
        return await _context.TiposConta.FindAsync(tipoContaId);
    }

    public async Task<Cliente?> ObterClientePorIdAsync(ulong clienteId)
    {
        return await _context.Clientes.FindAsync(clienteId);
    }

    public async Task<List<Cliente>> ObterTodosClientesAsync()
    {
        return await _context.Clientes.OrderBy(c => c.Nome).ToListAsync();
    }

    public async Task<List<TipoConta>> ObterTodosTiposContaAsync()
    {
        return await _context.TiposConta.OrderBy(t => t.TipoContaId).ToListAsync();
    }

    public async Task<List<Movimentacao>> ObterMovimentacoesPorContaAsync(ulong contaId)
    {
        return await _context.Movimentacoes
            .Where(m => m.ContaId == contaId)
            .OrderByDescending(m => m.DataMovimentacao)
            .ToListAsync();
    }

    public async Task AdicionarContaAsync(ContaBancaria conta)
    {
        await _context.ContasBancarias.AddAsync(conta);
    }

    public async Task AdicionarMovimentacaoAsync(Movimentacao movimentacao)
    {
        await _context.Movimentacoes.AddAsync(movimentacao);
    }

    public async Task AdicionarTransferenciaAsync(Transferencia transferencia)
    {
        await _context.Transferencias.AddAsync(transferencia);
    }

    public async Task SalvarAlteracoesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task RemoverContaAsync(ContaBancaria conta)
    {
        _context.ContasBancarias.Remove(conta);
        await _context.SaveChangesAsync();
    }
}