using KortexHub.Domain.Entities;

namespace KortexHub.Application.Interfaces.Services;

public interface IJwtTokenService
{
    (string Token, DateTime ExpiracaoUtc) GerarAccessToken(Usuario usuario);
    (string Token, string TokenHash, DateTime ExpiracaoUtc) GerarRefreshToken();
    string CalcularHashToken(string tokenPuro);
}