using System.ComponentModel.DataAnnotations;

namespace DesafioBanco.DTOs;

public class AtualizarContaDTO
{
    [Required(ErrorMessage = "O status é obrigatório (ATIVA, BLOQUEADA ou ENCERRADA).")]
    [RegularExpression("^(ATIVA|BLOQUEADA|ENCERRADA)$",
        ErrorMessage = "Status inválido. Use: ATIVA, BLOQUEADA ou ENCERRADA.")]
    public string Status { get; set; } = "ATIVA";

    [Range(typeof(decimal), "0", "1000000000", ErrorMessage = "O limite especial não pode ser negativo.")]
    public decimal LimiteEspecial { get; set; }
}