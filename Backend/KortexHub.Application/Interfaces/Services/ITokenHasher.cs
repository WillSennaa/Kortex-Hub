namespace KortexHub.Application.Interfaces.Services;

/// <summary>Hashes de segredos guardados no banco: refresh tokens e códigos enviados por e-mail.</summary>
public interface ITokenHasher
{
    /// <summary>SHA-256 do refresh token (já tem 512 bits aleatórios, não precisa de sal).</summary>
    string HashRefreshToken(string tokenPuro);

    /// <summary>
    /// HMAC-SHA256 com um segredo do servidor. Um código de 6 dígitos tem só 1 milhão de
    /// combinações; sem o segredo, um vazamento do banco não permite revertê-lo.
    /// </summary>
    string HashCodigo(string codigoPuro);

    /// <summary>Compara em tempo constante.</summary>
    bool CodigoConfere(string codigoInformado, string codigoHash);
}
