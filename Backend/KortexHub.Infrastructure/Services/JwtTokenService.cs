using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Common;
using KortexHub.Domain.Entities;
using KortexHub.Infrastructure.Configuracao;
using Microsoft.IdentityModel.Tokens;

namespace KortexHub.Infrastructure.Services;

public class JwtTokenService : IJwtTokenService
{
    private readonly JwtConfiguracao _configuracao;
    private readonly ITokenHasher _tokenHasher;
    private readonly TimeProvider _relogio;

    public JwtTokenService(JwtConfiguracao configuracao, ITokenHasher tokenHasher, TimeProvider relogio)
    {
        _configuracao = configuracao;
        _tokenHasher = tokenHasher;
        _relogio = relogio;
    }

    public (string Token, DateTime ExpiracaoUtc) GerarAccessToken(Usuario usuario)
    {
        var agoraUtc = _relogio.GetUtcNow().UtcDateTime;
        var expiracaoUtc = agoraUtc.AddMinutes(_configuracao.AccessTokenMinutes);
        var credentials = new SigningCredentials(_configuracao.ChaveAssinatura(), SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtConfiguracao.ClaimId, usuario.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, usuario.Email),
            new(JwtRegisteredClaimNames.Name, usuario.Nome),
            new(JwtConfiguracao.ClaimPerfil, usuario.TipoUsuario.ParaCodigo()), // "COMUM" ou "ADMIN"
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _configuracao.Issuer,
            audience: _configuracao.Audience,
            claims: claims,
            notBefore: agoraUtc,
            expires: expiracaoUtc,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiracaoUtc);
    }

    public (string Token, string TokenHash, DateTime ExpiracaoUtc) GerarRefreshToken()
    {
        var tokenPuro = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        var expiracaoUtc = _relogio.GetUtcNow().UtcDateTime.AddDays(_configuracao.RefreshTokenDays);

        return (tokenPuro, _tokenHasher.HashRefreshToken(tokenPuro), expiracaoUtc);
    }
}
