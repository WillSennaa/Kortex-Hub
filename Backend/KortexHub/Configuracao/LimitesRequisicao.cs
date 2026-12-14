using System.Globalization;
using System.Threading.RateLimiting;

namespace KortexHub.Api.Configuracao;

/// <summary>
/// RN35, por endereço IP: no máximo 10 requisições por minuto nos endpoints de login,
/// cadastro, recuperação de senha e códigos. Passou disso, 429 Too Many Requests.
/// </summary>
public static class LimitesRequisicao
{
    public const string Autenticacao = "autenticacao";

    public static IServiceCollection AddLimitesDeRequisicao(this IServiceCollection services, IConfiguration configuration)
    {
        var limitePorMinuto = configuration.GetValue("LimiteRequisicoes:AutenticacaoPorMinuto", 10);

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.OnRejected = async (contexto, cancellationToken) =>
            {
                if (contexto.Lease.TryGetMetadata(MetadataName.RetryAfter, out var espera))
                {
                    contexto.HttpContext.Response.Headers.RetryAfter =
                        ((int)Math.Ceiling(espera.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
                }

                await contexto.HttpContext.Response.WriteAsJsonAsync(
                    new { mensagem = "Muitas tentativas. Aguarde um minuto e tente de novo." },
                    cancellationToken);
            };

            options.AddPolicy(Autenticacao, httpContext => RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "desconhecido",
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = limitePorMinuto,
                    Window = TimeSpan.FromMinutes(1),
                    QueueLimit = 0
                }));
        });

        return services;
    }
}
