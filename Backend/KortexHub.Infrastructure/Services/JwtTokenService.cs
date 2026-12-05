using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace KortexHub.Infrastructure.Services;

public class JwtTokenService : IJwtTokenService
{
    private readonly IConfiguration _configuration;

    public JwtTokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public (string Token, DateTime ExpiracaoUtc) GerarAccessToken(Usuario usuario)
    {
        var secretKey = _configuration["Jwt:SecretKey"]
            ?? throw new InvalidOperationException("Jwt:SecretKey não foi configurada.");
        var issuer = _configuration["Jwt:Issuer"] ?? "KortexHub.Api";
        var audience = _configuration["Jwt:Audience"] ?? "KortexHub.Mobile";
        var minutosExpiracao = int.TryParse(_configuration["Jwt:AccessTokenMinutes"], out var m) ? m : 30;

        var expiracaoUtc = DateTime.UtcNow.AddMinutes(minutosExpiracao);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, usuario.Email),
            new(JwtRegisteredClaimNames.Name, usuario.Nome),
            new(ClaimTypes.Role, usuario.TipoUsuario),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var tokenDescriptor = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiracaoUtc,
            signingCredentials: credentials
        );

        var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        return (tokenString, expiracaoUtc);
    }

    public (string Token, string TokenHash, DateTime ExpiracaoUtc) GerarRefreshToken()
    {
        var bytesAleatorios = RandomNumberGenerator.GetBytes(64);
        var tokenPuro = Convert.ToBase64String(bytesAleatorios);
        var tokenHash = CalcularHashToken(tokenPuro);

        var diasExpiracao = int.TryParse(_configuration["Jwt:RefreshTokenDays"], out var d) ? d : 30;
        var expiracaoUtc = DateTime.UtcNow.AddDays(diasExpiracao);

        return (tokenPuro, tokenHash, expiracaoUtc);
    }

    public string CalcularHashToken(string tokenPuro)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(tokenPuro));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}