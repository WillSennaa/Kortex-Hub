using System.Security.Cryptography;
using KortexHub.Application.Interfaces.Services;

namespace KortexHub.Infrastructure.Services;

/// <summary>
/// PBKDF2-HMAC-SHA256 com sal aleatório (RN03). 600 mil iterações, como recomenda a OWASP
/// para esse algoritmo. Formato gravado: "iteracoes.sal.hash", em Base64.
/// Hashes antigos (100 mil iterações) continuam válidos e são refeitos no próximo login.
/// </summary>
public class PasswordHasher : IPasswordHasher
{
    public const int IteracoesPadrao = 600_000;
    private const int SaltSize = 16;
    private const int KeySize = 32;

    private readonly int _iteracoes;
    private readonly Lazy<string> _hashFicticio;

    public PasswordHasher() : this(IteracoesPadrao) { }

    /// <summary>Permite menos iterações nos testes automatizados.</summary>
    public PasswordHasher(int iteracoes)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(iteracoes, 1);
        _iteracoes = iteracoes;
        _hashFicticio = new Lazy<string>(() => GerarHash(Convert.ToBase64String(RandomNumberGenerator.GetBytes(16))));
    }

    public string GerarHash(string senha)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(senha, salt, _iteracoes, HashAlgorithmName.SHA256, KeySize);

        return $"{_iteracoes}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool Verificar(string senha, string senhaHash)
    {
        if (!TentarLer(senhaHash, out var iteracoes, out var salt, out var hashEsperado))
        {
            return false;
        }

        var hashCalculado = Rfc2898DeriveBytes.Pbkdf2(senha, salt, iteracoes, HashAlgorithmName.SHA256, hashEsperado.Length);
        return CryptographicOperations.FixedTimeEquals(hashCalculado, hashEsperado);
    }

    public bool PrecisaRehash(string senhaHash)
    {
        return !TentarLer(senhaHash, out var iteracoes, out var salt, out var hash)
            || iteracoes < _iteracoes
            || salt.Length < SaltSize
            || hash.Length < KeySize;
    }

    public void SimularVerificacao(string senha) => Verificar(senha, _hashFicticio.Value);

    private static bool TentarLer(string senhaHash, out int iteracoes, out byte[] salt, out byte[] hash)
    {
        iteracoes = 0;
        salt = [];
        hash = [];

        var partes = senhaHash.Split('.', 3);
        if (partes.Length != 3 || !int.TryParse(partes[0], out iteracoes) || iteracoes < 1)
        {
            return false;
        }

        try
        {
            salt = Convert.FromBase64String(partes[1]);
            hash = Convert.FromBase64String(partes[2]);
        }
        catch (FormatException)
        {
            return false;
        }

        return salt.Length > 0 && hash.Length > 0;
    }
}
