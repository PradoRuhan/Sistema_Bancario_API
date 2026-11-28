using DesafioBanco.DTOs;

namespace DesafioBanco.Services;

public interface ITokenService
{
    Task<LoginResponseDTO> AutenticarAsync(LoginDTO dto);
}