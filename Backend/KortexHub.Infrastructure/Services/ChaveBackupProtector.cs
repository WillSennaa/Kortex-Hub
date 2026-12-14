using System.Security.Cryptography;
using KortexHub.Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;

namespace KortexHub.Infrastructure.Services;

/// <summary>
/// ADR-11: cifra a chave de backup de cada usuário com AES-256-GCM usando a chave-mestra
/// do servidor. O id do usuário entra como dado associado, então a chave cifrada de um
/// usuário não pode ser copiada para a linha de outro.
/// Formato gravado: nonce (12 bytes) + tag (16 bytes) + chave cifrada (32 bytes).
/// </summary>
public class ChaveBackupProtector : IChaveBackupProtector
{
    public const int TamanhoChave = 32;
    private const int TamanhoNonce = 12;
    private const int TamanhoTag = 16;

    private readonly IReadOnlyDictionary<short, byte[]> _chavesMestras;

    public ChaveBackupProtector(IReadOnlyDictionary<short, byte[]> chavesMestras, short versaoAtual)
    {
        if (chavesMestras.Count == 0 || chavesMestras.Values.Any(c => c.Length != TamanhoChave))
        {
            throw new InvalidOperationException($"Toda chave-mestra de backup deve ter {TamanhoChave} bytes.");
        }

        if (!chavesMestras.ContainsKey(versaoAtual))
        {
            throw new InvalidOperationException($"Não existe chave-mestra de backup para a versão atual ({versaoAtual}).");
        }

        _chavesMestras = chavesMestras;
        VersaoAtual = versaoAtual;
    }

    /// <summary>
    /// Lê "Backup:VersaoChaveMestra" e "Backup:ChavesMestras:{versao}" (Base64 de 32 bytes).
    /// Para rotacionar: adicione a versão nova, mude VersaoChaveMestra e mantenha a antiga
    /// até todos os registros serem reenvelopados.
    /// </summary>
    public static ChaveBackupProtector DaConfiguracao(IConfiguration configuration)
    {
        if (!short.TryParse(configuration["Backup:VersaoChaveMestra"], out var versaoAtual))
        {
            throw new InvalidOperationException("Backup:VersaoChaveMestra não foi configurada.");
        }

        var chaves = new Dictionary<short, byte[]>();
        foreach (var secao in configuration.GetSection("Backup:ChavesMestras").GetChildren())
        {
            if (!short.TryParse(secao.Key, out var versao) || string.IsNullOrWhiteSpace(secao.Value))
            {
                throw new InvalidOperationException($"Entrada inválida em Backup:ChavesMestras: '{secao.Key}'.");
            }

            try
            {
                chaves[versao] = Convert.FromBase64String(secao.Value);
            }
            catch (FormatException)
            {
                throw new InvalidOperationException($"Backup:ChavesMestras:{versao} não está em Base64.");
            }
        }

        return new ChaveBackupProtector(chaves, versaoAtual);
    }

    public short VersaoAtual { get; }

    public byte[] GerarChave() => RandomNumberGenerator.GetBytes(TamanhoChave);

    public byte[] Proteger(byte[] chaveUsuario, Guid usuarioId)
    {
        var resultado = new byte[TamanhoNonce + TamanhoTag + chaveUsuario.Length];
        var nonce = resultado.AsSpan(0, TamanhoNonce);
        var tag = resultado.AsSpan(TamanhoNonce, TamanhoTag);
        var cifrado = resultado.AsSpan(TamanhoNonce + TamanhoTag);

        RandomNumberGenerator.Fill(nonce);
        using var aes = new AesGcm(_chavesMestras[VersaoAtual], TamanhoTag);
        aes.Encrypt(nonce, chaveUsuario, cifrado, tag, usuarioId.ToByteArray());

        return resultado;
    }

    public byte[] Desproteger(byte[] chaveCifrada, short versao, Guid usuarioId)
    {
        if (!_chavesMestras.TryGetValue(versao, out var chaveMestra))
        {
            throw new InvalidOperationException($"Chave-mestra de backup da versão {versao} não está configurada.");
        }

        if (chaveCifrada.Length <= TamanhoNonce + TamanhoTag)
        {
            throw new CryptographicException("Chave de backup cifrada em formato inválido.");
        }

        var nonce = chaveCifrada.AsSpan(0, TamanhoNonce);
        var tag = chaveCifrada.AsSpan(TamanhoNonce, TamanhoTag);
        var cifrado = chaveCifrada.AsSpan(TamanhoNonce + TamanhoTag);
        var chave = new byte[cifrado.Length];

        using var aes = new AesGcm(chaveMestra, TamanhoTag);
        aes.Decrypt(nonce, cifrado, tag, chave, usuarioId.ToByteArray());

        return chave;
    }
}
