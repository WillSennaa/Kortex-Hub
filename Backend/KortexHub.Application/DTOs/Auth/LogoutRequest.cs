namespace KortexHub.Application.DTOs.Auth;

public record LogoutRequest(
    string RefreshToken
);