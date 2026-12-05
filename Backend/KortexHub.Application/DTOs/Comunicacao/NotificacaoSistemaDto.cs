namespace KortexHub.Application.DTOs.Comunicacao;

public record NotificacaoSistemaDto(
    Guid Id,
    string Titulo,
    string Conteudo,
    DateTime CriadoEmUtc,
    DateTime? ExpiraEmUtc
);