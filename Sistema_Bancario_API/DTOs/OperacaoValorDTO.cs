using System.ComponentModel.DataAnnotations;

namespace Sistema_Bancario_API.DTOs;

public class OperacaoValorDTO
{
    [Required(ErrorMessage = "O valor da operação é obrigatório.")]
    [Range(0.01, 1000000.00, ErrorMessage = "O valor deve ser maior que zero.")]
    public decimal Valor { get; set; }

    [MaxLength(255)]
    public string? Descricao { get; set; }
}