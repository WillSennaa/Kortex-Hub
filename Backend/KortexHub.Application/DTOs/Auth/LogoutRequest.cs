using System.ComponentModel.DataAnnotations;

namespace KortexHub.Application.DTOs.Auth;

public record LogoutRequest(
    [Required, StringLength(200)] string RefreshToken
);
