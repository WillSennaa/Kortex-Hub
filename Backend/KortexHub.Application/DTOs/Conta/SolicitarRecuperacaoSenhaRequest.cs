using System.ComponentModel.DataAnnotations;
using KortexHub.Application.Validation;

namespace KortexHub.Application.DTOs.Conta;

/// <summary>Pedido anônimo de código para recuperar a senha.</summary>
public record SolicitarRecuperacaoSenhaRequest(
    [Required, EmailAddress, StringLength(FormatosValidacao.TamanhoMaxEmail)] string Email
);
