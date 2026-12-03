using KortexHub.Domain.Entities;

namespace KortexHub.Domain.Interfaces.Repositories;

public interface INotificacaoSistemaRepository
{
    Task<IReadOnlyList<NotificacaoSistema>> ListarAtivasAsync(DateTime dataReferenciaUtc, CancellationToken cancellationToken = default);
    Task AdicionarAsync(NotificacaoSistema notificacao, CancellationToken cancellationToken = default);
}