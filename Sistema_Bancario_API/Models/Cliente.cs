using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sistema_Bancario_API.Models;

[Table("clientes")]
public class Cliente
{
    [Key]
    [Column("cliente_id")]
    public ulong ClienteId { get; set; }

    [Required]
    [MaxLength(120)]
    [Column("nome")]
    public string Nome { get; set; } = string.Empty;

    [Required]
    [StringLength(11, MinimumLength = 11)]
    [Column("cpf")]
    public string Cpf { get; set; } = string.Empty;

    [MaxLength(150)]
    [Column("email")]
    public string? Email { get; set; }

    [MaxLength(20)]
    [Column("telefone")]
    public string? Telefone { get; set; }

    [Column("data_cadastro")]
    public DateTime DataCadastro { get; set; } = DateTime.Now;

    [Column("ativo")]
    public bool Ativo { get; set; } = true;

    // Relacionamento: Um cliente pode possuir várias contas bancárias
    public ICollection<ContaBancaria> Contas { get; set; } = new List<ContaBancaria>();
}