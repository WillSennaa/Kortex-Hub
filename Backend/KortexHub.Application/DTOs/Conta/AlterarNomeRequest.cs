using System.ComponentModel.DataAnnotations;
using KortexHub.Application.Validation;

namespace KortexHub.Application.DTOs.Conta;

public record AlterarNomeRequest(
    [Required, StringLength(FormatosValidacao.TamanhoMaxNome)] string Nome,
    [Required, StringLength(FormatosValidacao.TamanhoMaxNome)] string Sobrenome
);
