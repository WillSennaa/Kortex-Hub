using System.ComponentModel.DataAnnotations;
using KortexHub.Application.Validation;

namespace KortexHub.Application.DTOs.Auth;

public record LoginRequest(
    [Required, StringLength(FormatosValidacao.TamanhoMaxEmail)] string Email,
    [Required, StringLength(SenhaForteAttribute.TamanhoMaximo)] string Senha,
    [StringLength(100)] string? Dispositivo
);
