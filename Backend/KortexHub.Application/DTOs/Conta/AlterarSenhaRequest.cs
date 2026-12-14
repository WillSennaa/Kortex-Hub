using System.ComponentModel.DataAnnotations;
using KortexHub.Application.Validation;

namespace KortexHub.Application.DTOs.Conta;

public record AlterarSenhaRequest(
    [Required, RegularExpression(FormatosValidacao.Codigo, ErrorMessage = FormatosValidacao.MensagemCodigo)] string Codigo,
    [Required, SenhaForte] string NovaSenha,
    [StringLength(100)] string? Dispositivo = null
);
