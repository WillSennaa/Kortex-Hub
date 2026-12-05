using KortexHub.Application.DTOs.Backup;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Backup;

public class RegistrarBackupMetadadosUseCase
{
    private readonly IChaveBackupRepository _chaveBackupRepository;

    public RegistrarBackupMetadadosUseCase(IChaveBackupRepository chaveBackupRepository)
    {
        _chaveBackupRepository = chaveBackupRepository;
    }

    public async Task<BackupMetadadosDto> ExecutarAsync(
        Guid usuarioId,
        AtualizarBackupMetadadosRequest request,
        CancellationToken cancellationToken = default)
    {
        var agoraUtc = DateTime.UtcNow;
        var registro = await _chaveBackupRepository.ObterPorUsuarioIdAsync(usuarioId, cancellationToken);

        if (registro is null)
        {
            registro = new ChaveBackup
            {
                UsuarioId = usuarioId,
                ChaveCifrada = request.ChaveCifrada,
                Versao = request.Versao,
                CriadoEm = agoraUtc,
                AtualizadoEm = agoraUtc
            };

            await _chaveBackupRepository.AdicionarAsync(registro, cancellationToken);
        }
        else
        {
            registro.ChaveCifrada = request.ChaveCifrada;
            registro.Versao = request.Versao;
            registro.AtualizadoEm = agoraUtc;

            await _chaveBackupRepository.AtualizarAsync(registro, cancellationToken);
        }

        return new BackupMetadadosDto(
            registro.UsuarioId,
            registro.Versao,
            registro.CriadoEm,
            registro.AtualizadoEm
        );
    }
}