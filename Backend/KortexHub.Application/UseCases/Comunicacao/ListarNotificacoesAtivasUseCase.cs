using KortexHub.Application.DTOs.Comunicacao;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Comunicacao;

public class ListarNotificacoesAtivasUseCase
{
    private readonly INotificacaoSistemaRepository _notificacaoSistemaRepository;

    public ListarNotificacoesAtivasUseCase(INotificacaoSistemaRepository notificacaoSistemaRepository)
    {
        _notificacaoSistemaRepository = notificacaoSistemaRepository;
    }

    public async Task<IReadOnlyList<NotificacaoSistemaDto>> ExecutarAsync(
        CancellationToken cancellationToken = default)
    {
        var agoraUtc = DateTime.UtcNow;
        var notificacoes = await _notificacaoSistemaRepository.ListarAtivasAsync(agoraUtc, cancellationToken);

        return notificacoes
            .Select(n => new NotificacaoSistemaDto(
                n.Id,
                n.Titulo,
                n.Conteudo,
                n.CriadoEm,
                n.ExpiraEm
            ))
            .ToList();
    }
}