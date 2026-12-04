using Sistema_Bancario_API.Models;
using Microsoft.EntityFrameworkCore;

namespace Sistema_Bancario_API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Entidades do sistema bancário
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<TipoConta> TiposConta { get; set; }
    public DbSet<ContaBancaria> ContasBancarias { get; set; }
    public DbSet<Movimentacao> Movimentacoes { get; set; }
    public DbSet<Transferencia> Transferencias { get; set; }
    public DbSet<Emprestimo> Emprestimos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuração geral do banco
        modelBuilder.HasCharSet("utf8mb4");
        modelBuilder.UseCollation("utf8mb4_0900_ai_ci");

        // ==========================================
        // 1. CLIENTES
        // ==========================================

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.ToTable("clientes", tabela =>
            {
                tabela.HasCheckConstraint(
                    "chk_clientes_cpf",
                    "CHAR_LENGTH(cpf) = 11");
            });

            entity.HasKey(c => c.ClienteId);

            entity.Property(c => c.ClienteId)
                .ValueGeneratedOnAdd();

            entity.Property(c => c.Cpf)
                .HasColumnType("char(11)")
                .IsRequired();

            entity.HasIndex(c => c.Cpf)
                .IsUnique()
                .HasDatabaseName("uq_clientes_cpf");

            entity.HasIndex(c => c.Email)
                .IsUnique()
                .HasDatabaseName("uq_clientes_email");

            entity.Property(c => c.DataCadastro)
                .HasColumnType("datetime")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(c => c.Ativo)
                .HasDefaultValue(true);
        });

        // ==========================================
        // 2. TIPOS DE CONTA
        // ==========================================

        modelBuilder.Entity<TipoConta>(entity =>
        {
            entity.ToTable("tipos_conta", tabela =>
            {
                tabela.HasCheckConstraint(
                    "chk_tipos_conta_tarifa",
                    "tarifa_saque >= 0");

                tabela.HasCheckConstraint(
                    "chk_tipos_conta_rendimento",
                    "taxa_rendimento_mensal >= 0");

                tabela.HasCheckConstraint(
                    "chk_tipos_conta_limite",
                    "limite_especial_padrao >= 0");
            });

            entity.HasKey(t => t.TipoContaId);

            entity.Property(t => t.TipoContaId)
                .ValueGeneratedOnAdd();

            entity.HasIndex(t => t.Codigo)
                .IsUnique()
                .HasDatabaseName("uq_tipos_conta_codigo");

            entity.Property(t => t.TarifaSaque)
                .HasDefaultValue(0.00m);

            entity.Property(t => t.TaxaRendimentoMensal)
                .HasDefaultValue(0.00m);

            entity.Property(t => t.LimiteEspecialPadrao)
                .HasDefaultValue(0.00m);
        });

        // ==========================================
        // 3. CONTAS BANCÁRIAS
        // ==========================================

        modelBuilder.Entity<ContaBancaria>(entity =>
        {
            entity.ToTable("contas_bancarias", tabela =>
            {
                tabela.HasCheckConstraint(
                    "chk_contas_limite",
                    "limite_especial >= 0");

                tabela.HasCheckConstraint(
                    "chk_contas_saldo_limite",
                    "saldo >= -limite_especial");
            });

            entity.HasKey(c => c.ContaId);

            entity.Property(c => c.ContaId)
                .ValueGeneratedOnAdd();

            entity.HasIndex(c => c.NumeroConta)
                .IsUnique()
                .HasDatabaseName("uq_contas_numero");

            entity.HasIndex(c => c.ClienteId)
                .HasDatabaseName("idx_contas_cliente");

            entity.HasIndex(c => c.TipoContaId)
                .HasDatabaseName("idx_contas_tipo");

            entity.Property(c => c.Saldo)
                .HasDefaultValue(0.00m);

            entity.Property(c => c.LimiteEspecial)
                .HasDefaultValue(0.00m);

            entity.Property(c => c.Status)
                .HasDefaultValue("ATIVA");

            entity.Property(c => c.DataAbertura)
                .HasColumnType("datetime")
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(c => c.Cliente)
                .WithMany(c => c.Contas)
                .HasForeignKey(c => c.ClienteId)
                .HasConstraintName("fk_contas_cliente")
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.TipoConta)
                .WithMany(t => t.Contas)
                .HasForeignKey(c => c.TipoContaId)
                .HasConstraintName("fk_contas_tipo")
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==========================================
        // 4. MOVIMENTAÇÕES
        // ==========================================

        modelBuilder.Entity<Movimentacao>(entity =>
        {
            entity.ToTable("movimentacoes", tabela =>
            {
                tabela.HasCheckConstraint(
                    "chk_movimentacoes_valor",
                    "valor > 0");
            });

            entity.HasKey(m => m.MovimentacaoId);

            entity.Property(m => m.MovimentacaoId)
                .ValueGeneratedOnAdd();

            entity.HasIndex(m => new
            {
                m.ContaId,
                m.DataMovimentacao
            })
            .HasDatabaseName("idx_movimentacoes_conta_data");

            entity.Property(m => m.DataMovimentacao)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(m => m.Conta)
                .WithMany(c => c.Movimentacoes)
                .HasForeignKey(m => m.ContaId)
                .HasConstraintName("fk_movimentacoes_conta")
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==========================================
        // 5. TRANSFERÊNCIAS
        // ==========================================

        modelBuilder.Entity<Transferencia>(entity =>
        {
            entity.ToTable("transferencias", tabela =>
            {
                tabela.HasCheckConstraint(
                    "chk_transferencias_valor",
                    "valor > 0");

                tabela.HasCheckConstraint(
                    "chk_transferencias_contas_diferentes",
                    "conta_origem_id <> conta_destino_id");
            });

            entity.HasKey(t => t.TransferenciaId);

            entity.Property(t => t.TransferenciaId)
                .ValueGeneratedOnAdd();

            entity.HasIndex(t => t.ContaOrigemId)
                .HasDatabaseName("idx_transferencias_origem");

            entity.HasIndex(t => t.ContaDestinoId)
                .HasDatabaseName("idx_transferencias_destino");

            entity.Property(t => t.Status)
                .HasDefaultValue("PENDENTE");

            entity.Property(t => t.DataTransferencia)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(t => t.ContaOrigem)
                .WithMany()
                .HasForeignKey(t => t.ContaOrigemId)
                .HasConstraintName("fk_transferencias_origem")
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.ContaDestino)
                .WithMany()
                .HasForeignKey(t => t.ContaDestinoId)
                .HasConstraintName("fk_transferencias_destino")
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ==========================================
        // 6. EMPRÉSTIMOS
        // ==========================================

        modelBuilder.Entity<Emprestimo>(entity =>
        {
            entity.ToTable("emprestimos", tabela =>
            {
                tabela.HasCheckConstraint(
                    "chk_emprestimos_valor",
                    "valor_solicitado > 0");

                tabela.HasCheckConstraint(
                    "chk_emprestimos_juros",
                    "taxa_juros_mensal >= 0");

                tabela.HasCheckConstraint(
                    "chk_emprestimos_parcelas",
                    "quantidade_parcelas > 0");
            });

            entity.HasKey(e => e.EmprestimoId);

            entity.Property(e => e.EmprestimoId)
                .ValueGeneratedOnAdd();

            entity.HasIndex(e => e.ContaId)
                .HasDatabaseName("idx_emprestimos_conta");

            entity.Property(e => e.TaxaJurosMensal)
                .HasDefaultValue(0.00m);

            entity.Property(e => e.Status)
                .HasDefaultValue("SOLICITADO");

            entity.Property(e => e.DataSolicitacao)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(e => e.Conta)
                .WithMany()
                .HasForeignKey(e => e.ContaId)
                .HasConstraintName("fk_emprestimos_conta")
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
