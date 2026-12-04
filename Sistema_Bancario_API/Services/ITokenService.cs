using Sistema_Bancario_API.DTOs;

namespace Sistema_Bancario_API.Services;

public interface ITokenService
{
    Task<LoginResponseDTO> AutenticarAsync(LoginDTO dto);
}