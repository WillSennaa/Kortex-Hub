using KortexHub.Domain.Entities;

namespace KortexHub.Domain.Interfaces.Repositories;

public interface IChaveBackupRepository
{
    Task<ChaveBackup?> ObterPorUsuarioIdAsync(Guid usuarioId, CancellationToken cancellationToken = default);
    Task AdicionarAsync(ChaveBackup chaveBackup, CancellationToken cancellationToken = default);
    Task AtualizarAsync(ChaveBackup chaveBackup, CancellationToken cancellationToken = default);
}