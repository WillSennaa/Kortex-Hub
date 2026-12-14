using System.ComponentModel.DataAnnotations;
using KortexHub.Application.Validation;

namespace KortexHub.Application.DTOs.Auth;

public record RegistrarUsuarioRequest(
    [Required, StringLength(FormatosValidacao.TamanhoMaxNome)] string Nome,
    [Required, StringLength(FormatosValidacao.TamanhoMaxNome)] string Sobrenome,
    [Required, EmailAddress, StringLength(FormatosValidacao.TamanhoMaxEmail)] string Email,
    [Required, SenhaForte] string Senha
);
