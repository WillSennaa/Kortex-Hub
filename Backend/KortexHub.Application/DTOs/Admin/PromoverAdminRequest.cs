using System.ComponentModel.DataAnnotations;
using KortexHub.Application.Validation;

namespace KortexHub.Application.DTOs.Admin;

public record PromoverAdminRequest(
    [Required, EmailAddress, StringLength(FormatosValidacao.TamanhoMaxEmail)] string Email
);
