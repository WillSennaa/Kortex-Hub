namespace KortexHub.Application.DTOs.Comunicacao;

public record FeedbackDto(
    Guid Id,
    Guid UsuarioId,
    string Tipo,
    string Mensagem,
    DateTime EnviadoEmUtc,
    DateTime? RespondidoEmUtc,
    string? Resposta
);