using System.ComponentModel.DataAnnotations;
using KortexHub.Application.Validation;

namespace KortexHub.Application.DTOs.Conta;

public record RecuperarSenhaRequest(
    [Required, EmailAddress, StringLength(FormatosValidacao.TamanhoMaxEmail)] string Email,
    [Required, RegularExpression(FormatosValidacao.Codigo, ErrorMessage = FormatosValidacao.MensagemCodigo)] string Codigo,
    [Required, SenhaForte] string NovaSenha
);
