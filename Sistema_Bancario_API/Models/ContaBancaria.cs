using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_Bancario_API.Models;

[Table("contas_bancarias")]
public class ContaBancaria
{
    [Key]
    [Column("conta_id")]
    public ulong ContaId { get; set; }

    [Required]
    [MaxLength(20)]
    [Column("numero_conta")]
    public string NumeroConta { get; set; } = string.Empty;

    [Column("cliente_id")]
    public ulong ClienteId { get; set; }

    [Column("tipo_conta_id")]
    public ushort TipoContaId { get; set; }

    [Column("saldo", TypeName = "decimal(15,2)")]
    public decimal Saldo { get; set; }

    [Column("limite_especial", TypeName = "decimal(15,2)")]
    public decimal LimiteEspecial { get; set; }

    [Required]
    [Column("status", TypeName =
        "enum('ATIVA','BLOQUEADA','ENCERRADA')")]
    public string Status { get; set; } = "ATIVA";

    [Column("data_abertura")]
    public DateTime DataAbertura { get; set; } = DateTime.Now;

    // Propriedades de navegação (Chaves Estrangeiras)
    [ForeignKey("ClienteId")]
    public Cliente? Cliente { get; set; }

    [ForeignKey("TipoContaId")]
    public TipoConta? TipoConta { get; set; }

    public ICollection<Movimentacao> Movimentacoes { get; set; } = new List<Movimentacao>();
}