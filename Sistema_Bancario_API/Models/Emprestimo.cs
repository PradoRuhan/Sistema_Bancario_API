
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_Bancario_API.Models;

[Table("emprestimos")]
public class Emprestimo
{
    [Key]
    [Column("emprestimo_id", TypeName = "bigint unsigned")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public ulong EmprestimoId { get; set; }

    [Column("conta_id", TypeName = "bigint unsigned")]
    public ulong ContaId { get; set; }

    [Column("valor_solicitado", TypeName = "decimal(15,2)")]
    public decimal ValorSolicitado { get; set; }

    [Column("taxa_juros_mensal", TypeName = "decimal(5,2)")]
    public decimal TaxaJurosMensal { get; set; }

    [Column("quantidade_parcelas", TypeName = "smallint unsigned")]
    public ushort QuantidadeParcelas { get; set; }

    [Required]
    [Column("status", TypeName =
        "enum('SOLICITADO','APROVADO','REPROVADO','QUITADO')")]
    public string Status { get; set; } = "SOLICITADO";

    [Column("data_solicitacao", TypeName = "datetime")]
    public DateTime DataSolicitacao { get; set; } = DateTime.Now;

    [Column("data_aprovacao", TypeName = "date")]
    public DateTime? DataAprovacao { get; set; }

    [ForeignKey(nameof(ContaId))]
    public ContaBancaria? Conta { get; set; }
}
