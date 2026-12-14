using KortexHub.Domain.Entities;

namespace KortexHub.Application.DTOs.Comunicacao;

public record NotificacaoSistemaDto(
    Guid Id,
    string Titulo,
    string Conteudo,
    DateTime CriadoEmUtc,
    DateTime? ExpiraEmUtc
)
{
    public static NotificacaoSistemaDto De(NotificacaoSistema notificacao) => new(
        notificacao.Id,
        notificacao.Titulo,
        notificacao.Conteudo,
        notificacao.CriadoEm,
        notificacao.ExpiraEm);
}
