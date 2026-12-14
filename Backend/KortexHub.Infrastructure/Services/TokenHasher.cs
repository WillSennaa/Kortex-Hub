using System.Security.Cryptography;
using System.Text;
using KortexHub.Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;

namespace KortexHub.Infrastructure.Services;

public class TokenHasher : ITokenHasher
{
    public const int TamanhoMinimoSegredo = 32;

    private readonly byte[] _segredoCodigos;

    public TokenHasher(byte[] segredoCodigos)
    {
        if (segredoCodigos.Length < TamanhoMinimoSegredo)
        {
            throw new InvalidOperationException($"O segredo dos códigos precisa de pelo menos {TamanhoMinimoSegredo} bytes.");
        }

        _segredoCodigos = segredoCodigos;
    }

    /// <summary>Lê "Seguranca:SegredoCodigos" (texto com 32+ bytes), guardado fora do Git.</summary>
    public static TokenHasher DaConfiguracao(IConfiguration configuration)
    {
        var segredo = configuration["Seguranca:SegredoCodigos"];
        if (string.IsNullOrWhiteSpace(segredo))
        {
            throw new InvalidOperationException("Seguranca:SegredoCodigos não foi configurado.");
        }

        return new TokenHasher(Encoding.UTF8.GetBytes(segredo));
    }

    public string HashRefreshToken(string tokenPuro)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(tokenPuro));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public string HashCodigo(string codigoPuro)
    {
        var bytes = HMACSHA256.HashData(_segredoCodigos, Encoding.UTF8.GetBytes(codigoPuro));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public bool CodigoConfere(string codigoInformado, string codigoHash)
    {
        var calculado = Encoding.ASCII.GetBytes(HashCodigo(codigoInformado));
        var esperado = Encoding.ASCII.GetBytes(codigoHash);
        return CryptographicOperations.FixedTimeEquals(calculado, esperado);
    }
}
