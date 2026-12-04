using Sistema_Bancario_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Sistema_Bancario_API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Cada DbSet representa uma tabela do banco sistema_bancario_sprint2
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<TipoConta> TiposConta { get; set; }
    public DbSet<ContaBancaria> ContasBancarias { get; set; }
    public DbSet<Movimentacao> Movimentacoes { get; set; }
    public DbSet<Transferencia> Transferencias { get; set; }
    public DbSet<Emprestimo> Emprestimos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configura os dois relacionamentos de Transferencia com ContaBancaria
        modelBuilder.Entity<Transferencia>()
            .HasOne(t => t.ContaOrigem)
            .WithMany()
            .HasForeignKey(t => t.ContaOrigemId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Transferencia>()
            .HasOne(t => t.ContaDestino)
            .WithMany()
            .HasForeignKey(t => t.ContaDestinoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}