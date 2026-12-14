using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Auth;

public class LogoutUseCase
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ITokenHasher _tokenHasher;
    private readonly TimeProvider _relogio;

    public LogoutUseCase(
        IRefreshTokenRepository refreshTokenRepository,
        ITokenHasher tokenHasher,
        TimeProvider relogio)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _tokenHasher = tokenHasher;
        _relogio = relogio;
    }

    /// <summary>Idempotente: token desconhecido ou já revogado também responde sucesso.</summary>
    public async Task ExecutarAsync(LogoutRequest request, CancellationToken cancellationToken = default)
    {
        var tokenHash = _tokenHasher.HashRefreshToken(request.RefreshToken);
        var tokenSalvo = await _refreshTokenRepository.ObterPorTokenHashAsync(tokenHash, cancellationToken);

        if (tokenSalvo is not null && tokenSalvo.RevogadoEm is null)
        {
            await _refreshTokenRepository.RevogarSeAtivoAsync(tokenSalvo.Id, _relogio.GetUtcNow().UtcDateTime, cancellationToken);
        }
    }
}
