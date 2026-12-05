namespace KortexHub.Application.DTOs.Backup;

public record BackupMetadadosDto(
    Guid UsuarioId,
    short Versao,
    DateTime CriadoEmUtc,
    DateTime AtualizadoEmUtc
);