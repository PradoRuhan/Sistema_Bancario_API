using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_Bancario_API.Models;

[Table("transferencias")]
public class Transferencia
{
    [Key]
    [Column("transferencia_id")]
    public ulong TransferenciaId { get; set; }

    [Column("conta_origem_id")]
    public ulong ContaOrigemId { get; set; }

    [Column("conta_destino_id")]
    public ulong ContaDestinoId { get; set; }

    [Column("valor", TypeName = "decimal(15,2)")]
    public decimal Valor { get; set; }

    [Required]
    [Column("status")]
    public string Status { get; set; } = "CONCLUIDA";

    [MaxLength(255)]
    [Column("descricao")]
    public string? Descricao { get; set; }

    [Column("data_transferencia")]
    public DateTime DataTransferencia { get; set; } = DateTime.Now;

    [ForeignKey("ContaOrigemId")]
    public ContaBancaria? ContaOrigem { get; set; }

    [ForeignKey("ContaDestinoId")]
    public ContaBancaria? ContaDestino { get; set; }
}