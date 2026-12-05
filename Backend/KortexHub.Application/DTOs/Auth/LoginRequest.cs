namespace KortexHub.Application.DTOs.Auth;

public record LoginRequest(
    string Email,
    string Senha,
    string? Dispositivo
);