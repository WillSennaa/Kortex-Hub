using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Auth;

public class RefreshTokenUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IJwtTokenService _jwtTokenService;

    public RefreshTokenUseCase(
        IUsuarioRepository usuarioRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IJwtTokenService jwtTokenService)
    {
        _usuarioRepository = usuarioRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponse> ExecutarAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        var tokenHash = _jwtTokenService.CalcularHashToken(request.RefreshToken);
        var tokenSalvo = await _refreshTokenRepository.ObterPorTokenHashAsync(tokenHash, cancellationToken);

        if (tokenSalvo is null || tokenSalvo.RevogadoEm is not null || tokenSalvo.ExpiraEm <= DateTime.UtcNow)
        {
            throw new UnauthorizedAccessException("Refresh token inválido ou expirado.");
        }

        var usuario = await _usuarioRepository.ObterPorIdAsync(tokenSalvo.UsuarioId, cancellationToken);
        if (usuario is null || usuario.Status != "ATIVO")
        {
            throw new UnauthorizedAccessException("Usuário inválido ou inativo.");
        }

        var agoraUtc = DateTime.UtcNow;
        var (accessToken, accessExp) = _jwtTokenService.GerarAccessToken(usuario);
        var (novoRefreshTokenPuro, novoRefreshTokenHash, novoRefreshExp) = _jwtTokenService.GerarRefreshToken();

        var novoRefreshEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuario.Id,
            TokenHash = novoRefreshTokenHash,
            Dispositivo = request.Dispositivo ?? tokenSalvo.Dispositivo,
            CriadoEm = agoraUtc,
            ExpiraEm = novoRefreshExp,
            RevogadoEm = null,
            SubstituidoPor = null
        };

        await _refreshTokenRepository.AdicionarAsync(novoRefreshEntity, cancellationToken);

        tokenSalvo.RevogadoEm = agoraUtc;
        tokenSalvo.SubstituidoPor = novoRefreshEntity.Id;
        await _refreshTokenRepository.AtualizarAsync(tokenSalvo, cancellationToken);

        return new AuthResponse(
            accessToken,
            accessExp,
            novoRefreshTokenPuro,
            novoRefreshExp,
            new UsuarioDto(
                usuario.Id,
                usuario.Nome,
                usuario.Sobrenome,
                usuario.Email,
                usuario.Status,
                usuario.TipoUsuario
            )
        );
    }
}