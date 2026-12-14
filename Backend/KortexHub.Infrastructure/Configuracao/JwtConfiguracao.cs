using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace KortexHub.Infrastructure.Configuracao;

/// <summary>
/// Configuração do JWT lida e validada uma única vez, na subida da API.
/// Usada tanto para emitir (JwtTokenService) quanto para validar (Program.cs) os tokens.
/// </summary>
public sealed class JwtConfiguracao
{
    /// <summary>HMAC-SHA256 exige chave de pelo menos 256 bits.</summary>
    public const int TamanhoMinimoChave = 32;

    /// <summary>Nomes curtos dos claims, para o app ler o perfil direto do token (RN41).</summary>
    public const string ClaimId = "sub";
    public const string ClaimPerfil = "role";

    public required string SecretKey { get; init; }
    public required string Issuer { get; init; }
    public required string Audience { get; init; }
    public required int AccessTokenMinutes { get; init; }
    public required int RefreshTokenDays { get; init; }

    public static JwtConfiguracao Carregar(IConfiguration configuration)
    {
        var secretKey = configuration["Jwt:SecretKey"];
        if (string.IsNullOrWhiteSpace(secretKey) || Encoding.UTF8.GetByteCount(secretKey) < TamanhoMinimoChave)
        {
            throw new InvalidOperationException(
                $"Jwt:SecretKey não foi configurada ou tem menos de {TamanhoMinimoChave} bytes.");
        }

        return new JwtConfiguracao
        {
            SecretKey = secretKey,
            Issuer = configuration["Jwt:Issuer"] ?? "KortexHub.Api",
            Audience = configuration["Jwt:Audience"] ?? "KortexHub.Mobile",
            // ADR-10: access token de 15 minutos e refresh token de 30 dias.
            AccessTokenMinutes = LerInteiroPositivo(configuration, "Jwt:AccessTokenMinutes", 15),
            RefreshTokenDays = LerInteiroPositivo(configuration, "Jwt:RefreshTokenDays", 30)
        };
    }

    public SymmetricSecurityKey ChaveAssinatura() => new(Encoding.UTF8.GetBytes(SecretKey));

    public TokenValidationParameters ParametrosValidacao() => new()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = Issuer,
        ValidAudience = Audience,
        IssuerSigningKey = ChaveAssinatura(),
        NameClaimType = ClaimId,
        RoleClaimType = ClaimPerfil,
        ClockSkew = TimeSpan.Zero
    };

    private static int LerInteiroPositivo(IConfiguration configuration, string chave, int padrao)
    {
        var valor = configuration[chave];
        if (valor is null)
        {
            return padrao;
        }

        return int.TryParse(valor, out var numero) && numero > 0
            ? numero
            : throw new InvalidOperationException($"{chave} deve ser um número inteiro positivo.");
    }
}
