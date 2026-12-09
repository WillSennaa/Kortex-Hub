using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Auth;

public class LoginUseCase
{
    private const short MaxFalhasLogin = 5;
    private static readonly TimeSpan DuracaoBloqueio = TimeSpan.FromMinutes(15);

    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public LoginUseCase(
        IUsuarioRepository usuarioRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _usuarioRepository = usuarioRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponse> ExecutarAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var agoraUtc = DateTime.UtcNow;
        var usuario = await _usuarioRepository.ObterPorEmailAsync(request.Email, cancellationToken);

        if (usuario is null || usuario.Status != "ATIVO")
        {
            throw new UnauthorizedAccessException("Credenciais inválidas ou conta inativa.");
        }

        if (usuario.BloqueadoAte.HasValue && usuario.BloqueadoAte.Value > agoraUtc)
        {
            throw new UnauthorizedAccessException("Login temporariamente bloqueado por excesso de tentativas. Tente novamente mais tarde.");
        }

        if (!_passwordHasher.Verificar(request.Senha, usuario.SenhaHash))
        {
            if (usuario.BloqueadoAte.HasValue && usuario.BloqueadoAte.Value <= agoraUtc)
            {
                usuario.FalhasLogin = 0;
                usuario.BloqueadoAte = null;
            }

            usuario.FalhasLogin = usuario.FalhasLogin < short.MaxValue
                ? (short)(usuario.FalhasLogin + 1)
                : short.MaxValue;

            if (usuario.FalhasLogin >= MaxFalhasLogin)
            {
                usuario.BloqueadoAte = agoraUtc.Add(DuracaoBloqueio);
            }

            usuario.AtualizadoEm = agoraUtc;
            await _usuarioRepository.AtualizarAsync(usuario, cancellationToken);

            throw new UnauthorizedAccessException("Credenciais inválidas ou conta inativa.");
        }

        if (usuario.FalhasLogin > 0 || usuario.BloqueadoAte.HasValue)
        {
            usuario.FalhasLogin = 0;
            usuario.BloqueadoAte = null;
            usuario.AtualizadoEm = agoraUtc;
            await _usuarioRepository.AtualizarAsync(usuario, cancellationToken);
        }

        var (accessToken, accessExp) = _jwtTokenService.GerarAccessToken(usuario);
        var (refreshTokenPuro, refreshTokenHash, refreshExp) = _jwtTokenService.GerarRefreshToken();

        var refreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuario.Id,
            TokenHash = refreshTokenHash,
            Dispositivo = request.Dispositivo,
            CriadoEm = agoraUtc,
            ExpiraEm = refreshExp,
            RevogadoEm = null,
            SubstituidoPor = null
        };

        await _refreshTokenRepository.AdicionarAsync(refreshTokenEntity, cancellationToken);

        return new AuthResponse(
            accessToken,
            accessExp,
            refreshTokenPuro,
            refreshExp,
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