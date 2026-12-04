using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Sistema_Bancario_API.DTOs;
using Sistema_Bancario_API.Repositories;
using Microsoft.IdentityModel.Tokens;

namespace Sistema_Bancario_API.Services;

public class TokenService : ITokenService
{
    private readonly IContaRepository _repository;
    private readonly IConfiguration _configuration;

    public TokenService(IContaRepository repository, IConfiguration configuration)
    {
        _repository = repository;
        _configuration = configuration;
    }

    public async Task<LoginResponseDTO> AutenticarAsync(LoginDTO dto)
    {
        ulong clienteId;
        string nome;
        string perfil;

        // 1. Verifica se é o acesso administrativo de Gerente
        var gerenteEmail = _configuration["Gerente:Email"];
        var gerenteCpf = _configuration["Gerente:Cpf"];

        if (!string.IsNullOrWhiteSpace(gerenteEmail)
            && !string.IsNullOrWhiteSpace(gerenteCpf)
            && dto.Email.Equals(gerenteEmail, StringComparison.OrdinalIgnoreCase)
            && dto.Cpf == gerenteCpf)
        {
            clienteId = 0;
            nome = "Gerente do Banco";
            perfil = "Gerente";
        }
        else
        {
            // 2. Busca o cliente real cadastrado no MySQL
            var cliente = await _repository.ObterClientePorEmailECpfAsync(dto.Email, dto.Cpf)
                ?? throw new UnauthorizedAccessException("E-mail ou CPF inválidos, ou cliente inativo.");

            clienteId = cliente.ClienteId;
            nome = cliente.Nome;
            perfil = "Cliente";
        }

        // 3. Monta as Claims (informações gravadas dentro do Payload do JWT)
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, clienteId.ToString()),
            new Claim(ClaimTypes.Name, nome),
            new Claim(ClaimTypes.Email, dto.Email),
            new Claim(ClaimTypes.Role, perfil)
        };

        // 4. Gera a assinatura criptográfica HMAC SHA256
        var chaveSecreta = _configuration["Jwt:Key"]!;
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(chaveSecreta));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var expiracao = DateTime.UtcNow.AddHours(2);

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: expiracao,
            signingCredentials: creds
        );

        return new LoginResponseDTO
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiraEm = expiracao,
            ClienteId = clienteId,
            Nome = nome,
            Perfil = perfil
        };
    }
}