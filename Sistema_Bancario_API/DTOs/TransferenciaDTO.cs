using System.ComponentModel.DataAnnotations;

namespace Sistema_Bancario_API.DTOs;

public class TransferenciaDTO
{
    [Required(ErrorMessage = "A conta de origem é obrigatória.")]
    public ulong ContaOrigemId { get; set; }

    [Required(ErrorMessage = "A conta de destino é obrigatória.")]
    public ulong ContaDestinoId { get; set; }

    [Required(ErrorMessage = "O valor da transferência é obrigatório.")]
    [Range(0.01, 1000000.00, ErrorMessage = "O valor deve ser maior que zero.")]
    public decimal Valor { get; set; }

    [MaxLength(255)]
    public string? Descricao { get; set; }
}