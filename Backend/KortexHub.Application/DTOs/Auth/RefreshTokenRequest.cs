using System.ComponentModel.DataAnnotations;

namespace KortexHub.Application.DTOs.Auth;

public record RefreshTokenRequest(
    [Required, StringLength(200)] string RefreshToken,
    [StringLength(100)] string? Dispositivo
);
