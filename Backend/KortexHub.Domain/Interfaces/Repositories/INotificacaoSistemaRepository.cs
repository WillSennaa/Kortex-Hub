using KortexHub.Domain.Entities;

namespace KortexHub.Domain.Interfaces.Repositories;

public interface INotificacaoSistemaRepository
{
    Task<IReadOnlyList<NotificacaoSistema>> ListarAtivasAsync(DateTime dataReferenciaUtc, CancellationToken cancellationToken = default);
    Task<NotificacaoSistema?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AdicionarAsync(NotificacaoSistema notificacao, CancellationToken cancellationToken = default);
    Task AtualizarAsync(NotificacaoSistema notificacao, CancellationToken cancellationToken = default);
}
