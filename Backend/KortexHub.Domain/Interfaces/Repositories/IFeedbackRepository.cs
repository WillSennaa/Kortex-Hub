using KortexHub.Domain.Entities;

namespace KortexHub.Domain.Interfaces.Repositories;

public interface IFeedbackRepository
{
    Task AdicionarAsync(Feedback feedback, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Feedback>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default);
}