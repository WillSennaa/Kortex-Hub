namespace KortexHub.Application.Interfaces.Services;

/// <summary>
/// Custódia da chave de backup (ADR-11): gera a chave AES-256 do usuário e a cifra
/// com a chave-mestra do servidor, que fica só em variável de ambiente.
/// </summary>
public interface IChaveBackupProtector
{
    /// <summary>Versão da chave-mestra usada para cifrar chaves novas (coluna chaves_backup.versao).</summary>
    short VersaoAtual { get; }

    /// <summary>Gera uma chave AES-256 aleatória para o usuário.</summary>
    byte[] GerarChave();

    /// <summary>Cifra a chave do usuário com a chave-mestra atual, amarrada ao id do usuário.</summary>
    byte[] Proteger(byte[] chaveUsuario, Guid usuarioId);

    /// <summary>Decifra com a chave-mestra da versão informada.</summary>
    byte[] Desproteger(byte[] chaveCifrada, short versao, Guid usuarioId);
}
