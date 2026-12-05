namespace KortexHub.Application.DTOs.Comunicacao;

public record CriarFeedbackRequest(
    string Tipo, // "BUG", "SUGESTAO" ou "OUTRO"
    string Mensagem
);