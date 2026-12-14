namespace KortexHub.Application.DTOs.Backup;

/// <summary>
/// Chave AES-256 do backup em Base64 (ADR-11). O app guarda no SecureStore e usa para
/// cifrar e decifrar o arquivo do Google Drive.
/// </summary>
public record ChaveBackupDto(
    string Chave,
    DateTime CriadoEmUtc,
    DateTime AtualizadoEmUtc
);
