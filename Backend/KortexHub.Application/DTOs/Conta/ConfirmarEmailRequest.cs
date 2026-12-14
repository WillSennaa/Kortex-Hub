using System.ComponentModel.DataAnnotations;
using KortexHub.Application.Validation;

namespace KortexHub.Application.DTOs.Conta;

public record ConfirmarEmailRequest(
    [Required, RegularExpression(FormatosValidacao.Codigo, ErrorMessage = FormatosValidacao.MensagemCodigo)] string Codigo
);
