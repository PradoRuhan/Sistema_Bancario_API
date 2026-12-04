using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_Bancario_API.Models;

[Table("movimentacoes")]
public class Movimentacao
{
    [Key]
    [Column("movimentacao_id", TypeName = "bigint unsigned")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public ulong MovimentacaoId { get; set; }

    [Column("conta_id", TypeName = "bigint unsigned")]
    public ulong ContaId { get; set; }

    [Required]
    [Column("tipo", TypeName =
        "enum('DEPOSITO','SAQUE','TRANSFERENCIA_ENTRADA','TRANSFERENCIA_SAIDA','RENDIMENTO','TARIFA','PAGAMENTO_EMPRESTIMO')")]
    public string Tipo { get; set; } = string.Empty;

    [Column("valor", TypeName = "decimal(15,2)")]
    public decimal Valor { get; set; }

    [Column("saldo_apos", TypeName = "decimal(15,2)")]
    public decimal? SaldoApos { get; set; }

    [MaxLength(255)]
    [Column("descricao", TypeName = "varchar(255)")]
    public string? Descricao { get; set; }

    [Column("data_movimentacao", TypeName = "datetime")]
    public DateTime DataMovimentacao { get; set; } = DateTime.Now;

    [ForeignKey(nameof(ContaId))]
    public ContaBancaria? Conta { get; set; }
}
