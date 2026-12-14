using System.ComponentModel.DataAnnotations;
using KortexHub.Application.Validation;

namespace KortexHub.Application.DTOs.Conta;

/// <summary>O novo e-mail é o que foi informado ao pedir o código; o código foi enviado a ele.</summary>
public record AlterarEmailRequest(
    [Required, RegularExpression(FormatosValidacao.Codigo, ErrorMessage = FormatosValidacao.MensagemCodigo)] string Codigo
);
