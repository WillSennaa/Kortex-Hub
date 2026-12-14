using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.Services;

/// <summary>Resultado da emissão: a resposta para o app e o id do refresh token criado.</summary>
public record SessaoEmitida(AuthResponse Resposta, Guid RefreshTokenId);

/// <summary>Cria o par access token + refresh token de uma sessão (ADR-10). Usado por login, refresh e troca de senha.</summary>
public class EmissorSessao
{
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly TimeProvider _relogio;

    public EmissorSessao(
        IJwtTokenService jwtTokenService,
        IRefreshTokenRepository refreshTokenRepository,
        TimeProvider relogio)
    {
        _jwtTokenService = jwtTokenService;
        _refreshTokenRepository = refreshTokenRepository;
        _relogio = relogio;
    }

    public async Task<SessaoEmitida> EmitirAsync(
        Usuario usuario,
        string? dispositivo,
        CancellationToken cancellationToken = default)
    {
        var (accessToken, accessExp) = _jwtTokenService.GerarAccessToken(usuario);
        var (refreshPuro, refreshHash, refreshExp) = _jwtTokenService.GerarRefreshToken();

        var refreshToken = RefreshToken.Criar(
            usuario.Id,
            refreshHash,
            dispositivo,
            _relogio.GetUtcNow().UtcDateTime,
            refreshExp);

        await _refreshTokenRepository.AdicionarAsync(refreshToken, cancellationToken);

        var resposta = new AuthResponse(accessToken, accessExp, refreshPuro, refreshExp, UsuarioDto.De(usuario));
        return new SessaoEmitida(resposta, refreshToken.Id);
    }
}
