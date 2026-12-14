namespace KortexHub.Domain.Entities;

/// <summary>
/// Chave AES do backup do usuário, guardada cifrada pela chave-mestra do servidor (ADR-11).
/// <see cref="Versao"/> é a versão da chave-mestra usada, para permitir rotação.
/// </summary>
public class ChaveBackup
{
    private ChaveBackup() { } // EF Core

    public Guid UsuarioId { get; private set; }
    public byte[] ChaveCifrada { get; private set; } = [];
    public short Versao { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public DateTime AtualizadoEm { get; private set; }

    public static ChaveBackup Criar(Guid usuarioId, byte[] chaveCifrada, short versao, DateTime agoraUtc)
    {
        return new ChaveBackup
        {
            UsuarioId = usuarioId,
            ChaveCifrada = chaveCifrada,
            Versao = versao,
            CriadoEm = agoraUtc,
            AtualizadoEm = agoraUtc
        };
    }

    /// <summary>Guarda a mesma chave cifrada com outra versão da chave-mestra (rotação).</summary>
    public void Reenvelopar(byte[] chaveCifrada, short versao, DateTime agoraUtc)
    {
        ChaveCifrada = chaveCifrada;
        Versao = versao;
        AtualizadoEm = agoraUtc;
    }
}
