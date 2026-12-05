namespace KortexHub.Application.DTOs.Auth;

public record RefreshTokenRequest(
    string RefreshToken,
    string? Dispositivo
);