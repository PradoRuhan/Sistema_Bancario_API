using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_Bancario_API.Models;

[Table("movimentacoes")]
public class Movimentacao
{
    [Key]
    [Column("movimentacao_id")]
    public ulong MovimentacaoId { get; set; }

    [Column("conta_id")]
    public ulong ContaId { get; set; }

    [Required]
    [Column("tipo")]
    public string Tipo { get; set; } = string.Empty; // DEPOSITO, SAQUE, TRANSFERENCIA_ENTRADA, etc.

    [Column("valor", TypeName = "decimal(15,2)")]
    public decimal Valor { get; set; }

    [Column("saldo_apos", TypeName = "decimal(15,2)")]
    public decimal? SaldoApos { get; set; }

    [MaxLength(255)]
    [Column("descricao")]
    public string? Descricao { get; set; }

    [Column("data_movimentacao")]
    public DateTime DataMovimentacao { get; set; } = DateTime.Now;

    [ForeignKey("ContaId")]
    public ContaBancaria? Conta { get; set; }
}