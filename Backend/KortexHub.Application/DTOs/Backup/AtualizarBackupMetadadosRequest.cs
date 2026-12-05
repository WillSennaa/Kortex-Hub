namespace KortexHub.Application.DTOs.Backup;

public record AtualizarBackupMetadadosRequest(
    byte[] ChaveCifrada,
    short Versao = 1
);