namespace Sistema_Bancario_API.DTOs;

public class LoginResponseDTO
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiraEm { get; set; }
    public ulong ClienteId { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Perfil { get; set; } = string.Empty;
}