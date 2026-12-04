
using System.ComponentModel.DataAnnotations;

namespace Sistema_Bancario_API.DTOs;

public class TransferenciaDTO
{
    [Required(ErrorMessage = "A conta de origem é obrigatória.")]
    [Range(typeof(ulong), "1", "18446744073709551615",
        ErrorMessage = "O ID da conta de origem é inválido.")]
    public ulong ContaOrigemId { get; set; }

    [Required(ErrorMessage = "A conta de destino é obrigatória.")]
    [Range(typeof(ulong), "1", "18446744073709551615",
        ErrorMessage = "O ID da conta de destino é inválido.")]
    public ulong ContaDestinoId { get; set; }

    [Required(ErrorMessage = "O valor da transferência é obrigatório.")]
    [Range(0.01, 1000000.00,
        ErrorMessage = "O valor deve estar entre R$ 0,01 e R$ 1.000.000,00.")]
    public decimal Valor { get; set; }

    [MaxLength(255)]
    public string? Descricao { get; set; }
}
