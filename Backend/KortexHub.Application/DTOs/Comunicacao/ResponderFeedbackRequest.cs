using System.ComponentModel.DataAnnotations;
using KortexHub.Application.Validation;

namespace KortexHub.Application.DTOs.Comunicacao;

public record ResponderFeedbackRequest(
    [Required, StringLength(FormatosValidacao.TamanhoMaxTexto)] string Resposta
);
