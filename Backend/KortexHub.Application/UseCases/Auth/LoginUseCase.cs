using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Auth;

public class LoginUseCase
{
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
        var usuario = await _usuarioRepository.ObterPorEmailAsync(request.Email, cancellationToken);

        if (usuario is null || usuario.Status != "ATIVO")
        {
            throw new UnauthorizedAccessException("Credenciais inválidas ou conta inativa.");
        }

        if (!_passwordHasher.Verificar(request.Senha, usuario.SenhaHash))
        {
            throw new UnauthorizedAccessException("Credenciais inválidas ou conta inativa.");
        }

        var (accessToken, accessExp) = _jwtTokenService.GerarAccessToken(usuario);
        var (refreshTokenPuro, refreshTokenHash, refreshExp) = _jwtTokenService.GerarRefreshToken();

        var refreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuario.Id,
            TokenHash = refreshTokenHash,
            Dispositivo = request.Dispositivo,
            CriadoEm = DateTime.UtcNow,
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