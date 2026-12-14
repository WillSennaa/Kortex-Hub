using KortexHub.Application.DTOs.Comunicacao;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Comunicacao;

public class ListarNotificacoesAtivasUseCase
{
    private readonly INotificacaoSistemaRepository _notificacaoSistemaRepository;
    private readonly TimeProvider _relogio;

    public ListarNotificacoesAtivasUseCase(
        INotificacaoSistemaRepository notificacaoSistemaRepository,
        TimeProvider relogio)
    {
        _notificacaoSistemaRepository = notificacaoSistemaRepository;
        _relogio = relogio;
    }

    public async Task<IReadOnlyList<NotificacaoSistemaDto>> ExecutarAsync(
        CancellationToken cancellationToken = default)
    {
        var notificacoes = await _notificacaoSistemaRepository.ListarAtivasAsync(
            _relogio.GetUtcNow().UtcDateTime,
            cancellationToken);

        return notificacoes.Select(NotificacaoSistemaDto.De).ToList();
    }
}
