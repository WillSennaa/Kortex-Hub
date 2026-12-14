using KortexHub.Domain.Common;
using KortexHub.Domain.Entities;

namespace KortexHub.Application.DTOs.Comunicacao;

/// <param name="Status">AGUARDANDO ou RESPONDIDO (UC12).</param>
public record FeedbackDto(
    Guid Id,
    Guid UsuarioId,
    string Tipo,
    string Status,
    string Mensagem,
    DateTime EnviadoEmUtc,
    string? Resposta,
    DateTime? RespondidoEmUtc
)
{
    public static FeedbackDto De(Feedback feedback) => new(
        feedback.Id,
        feedback.UsuarioId,
        feedback.Tipo.ParaCodigo(),
        feedback.FoiRespondido ? "RESPONDIDO" : "AGUARDANDO",
        feedback.Mensagem,
        feedback.EnviadoEm,
        feedback.Resposta,
        feedback.RespondidoEm);
}
