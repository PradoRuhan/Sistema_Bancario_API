using System.ComponentModel.DataAnnotations;

namespace Sistema_Bancario_API.DTOs;

public class CriarContaDTO
{
    [Required(ErrorMessage = "O número da conta é obrigatório.")]
    [StringLength(20, MinimumLength = 4, ErrorMessage = "O número da conta deve ter entre 4 e 20 caracteres.")]
    public string NumeroConta { get; set; } = string.Empty;

    [Required(ErrorMessage = "O ID do cliente é obrigatório.")]
    [Range(typeof(ulong), "1", "18446744073709551615", ErrorMessage = "ClienteId inválido.")]
    public ulong ClienteId { get; set; }

    [Required(ErrorMessage = "O tipo de conta é obrigatório (1=Corrente, 2=Poupança, 3=Empresarial).")]
    [Range(1, 3, ErrorMessage = "TipoContaId deve ser 1, 2 ou 3.")]
    public ushort TipoContaId { get; set; }

    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "O depósito inicial não pode ser negativo.")]
    public decimal DepositoInicial { get; set; } = 0.00m;
}