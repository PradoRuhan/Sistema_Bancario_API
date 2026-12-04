using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_Bancario_API.Models;

[Table("transferencias")]
public class Transferencia
{
    [Key]
    [Column("transferencia_id", TypeName = "bigint unsigned")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public ulong TransferenciaId { get; set; }

    [Column("conta_origem_id", TypeName = "bigint unsigned")]
    public ulong ContaOrigemId { get; set; }

    [Column("conta_destino_id", TypeName = "bigint unsigned")]
    public ulong ContaDestinoId { get; set; }

    [Column("valor", TypeName = "decimal(15,2)")]
    public decimal Valor { get; set; }

    [Required]
    [Column("status", TypeName =
        "enum('PENDENTE','CONCLUIDA','CANCELADA')")]
    public string Status { get; set; } = "CONCLUIDA";

    [MaxLength(255)]
    [Column("descricao", TypeName = "varchar(255)")]
    public string? Descricao { get; set; }

    [Column("data_transferencia", TypeName = "datetime")]
    public DateTime DataTransferencia { get; set; } = DateTime.Now;

    [ForeignKey(nameof(ContaOrigemId))]
    public ContaBancaria? ContaOrigem { get; set; }

    [ForeignKey(nameof(ContaDestinoId))]
    public ContaBancaria? ContaDestino { get; set; }
}
