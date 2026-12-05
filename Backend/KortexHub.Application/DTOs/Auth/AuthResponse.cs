namespace KortexHub.Application.DTOs.Auth;

public record AuthResponse(
    string AccessToken,
    DateTime AccessTokenExpiracaoUtc,
    string RefreshToken,
    DateTime RefreshTokenExpiracaoUtc,
    UsuarioDto Usuario
);