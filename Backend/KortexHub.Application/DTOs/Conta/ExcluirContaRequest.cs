using System.ComponentModel.DataAnnotations;
using KortexHub.Application.Validation;

namespace KortexHub.Application.DTOs.Conta;

public record ExcluirContaRequest(
    [Required, RegularExpression(FormatosValidacao.Codigo, ErrorMessage = FormatosValidacao.MensagemCodigo)] string Codigo,
    [Required, StringLength(SenhaForteAttribute.TamanhoMaximo)] string SenhaAtual
);
