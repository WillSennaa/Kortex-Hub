using KortexHub.Application.DTOs.Backup;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Backup;

public class ObterBackupMetadadosUseCase
{
    private readonly IChaveBackupRepository _chaveBackupRepository;

    public ObterBackupMetadadosUseCase(IChaveBackupRepository chaveBackupRepository)
    {
        _chaveBackupRepository = chaveBackupRepository;
    }

    public async Task<BackupMetadadosDto?> ExecutarAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        var registro = await _chaveBackupRepository.ObterPorUsuarioIdAsync(usuarioId, cancellationToken);
        if (registro is null)
        {
            return null;
        }

        return new BackupMetadadosDto(
            registro.UsuarioId,
            registro.Versao,
            registro.CriadoEm,
            registro.AtualizadoEm
        );
    }
}