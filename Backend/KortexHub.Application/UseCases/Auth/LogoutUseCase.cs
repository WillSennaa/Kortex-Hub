using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Auth;

public class LogoutUseCase
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IJwtTokenService _jwtTokenService;

    public LogoutUseCase(
        IRefreshTokenRepository refreshTokenRepository,
        IJwtTokenService jwtTokenService)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _jwtTokenService = jwtTokenService;
    }

    public async Task ExecutarAsync(LogoutRequest request, CancellationToken cancellationToken = default)
    {
        var tokenHash = _jwtTokenService.CalcularHashToken(request.RefreshToken);
        var tokenSalvo = await _refreshTokenRepository.ObterPorTokenHashAsync(tokenHash, cancellationToken);

        if (tokenSalvo is not null && tokenSalvo.RevogadoEm is null)
        {
            tokenSalvo.RevogadoEm = DateTime.UtcNow;
            await _refreshTokenRepository.AtualizarAsync(tokenSalvo, cancellationToken);
        }
    }
}