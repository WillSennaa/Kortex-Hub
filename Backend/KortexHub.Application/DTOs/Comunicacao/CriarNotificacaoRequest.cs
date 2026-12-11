namespace KortexHub.Application.DTOs.Comunicacao;

public record CriarNotificacaoRequest(
    string Titulo,
    string Conteudo,
    DateTime? DataExpiracao
);