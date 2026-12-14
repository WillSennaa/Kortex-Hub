using System.ComponentModel.DataAnnotations;
using KortexHub.Application.Validation;

namespace KortexHub.Application.DTOs.Conta;

public record DesativarContaRequest(
    [Required, StringLength(SenhaForteAttribute.TamanhoMaximo)] string SenhaAtual
);
