
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_Bancario_API.Models;

[Table("tipos_conta")]
public class TipoConta
{
    [Key]
    [Column("tipo_conta_id", TypeName = "smallint unsigned")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public ushort TipoContaId { get; set; }

    [Required]
    [MaxLength(25)]
    [Column("codigo", TypeName = "varchar(25)")]
    public string Codigo { get; set; } = string.Empty;

    [Required]
    [MaxLength(60)]
    [Column("nome", TypeName = "varchar(60)")]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(255)]
    [Column("descricao", TypeName = "varchar(255)")]
    public string? Descricao { get; set; }

    [Column("tarifa_saque", TypeName = "decimal(10,2)")]
    public decimal TarifaSaque { get; set; }

    [Column("taxa_rendimento_mensal", TypeName = "decimal(5,2)")]
    public decimal TaxaRendimentoMensal { get; set; }

    [Column("limite_especial_padrao", TypeName = "decimal(15,2)")]
    public decimal LimiteEspecialPadrao { get; set; }

    public ICollection<ContaBancaria> Contas { get; set; }
        = new List<ContaBancaria>();
}
