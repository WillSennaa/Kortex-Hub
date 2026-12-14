using System.ComponentModel.DataAnnotations;
using KortexHub.Application.Validation;

namespace KortexHub.Application.DTOs.Comunicacao;

public record CriarFeedbackRequest(
    [Required] string Tipo, // "BUG", "SUGESTAO" ou "OUTRO"
    [Required, StringLength(FormatosValidacao.TamanhoMaxTexto)] string Mensagem
);
