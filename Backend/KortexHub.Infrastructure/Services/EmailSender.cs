using KortexHub.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace KortexHub.Infrastructure.Services;

public class EmailSender : IEmailSender
{
    private readonly ILogger<EmailSender> _logger;

    public EmailSender(ILogger<EmailSender> logger)
    {
        _logger = logger;
    }

    public Task EnviarCodigoVerificacaoAsync(
        string destinatarioEmail,
        string codigoPuro,
        string tipoCodigo,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[DEV EMAIL] Tipo: {TipoCodigo} | Para: {Destinatario} | Código: {Codigo}",
            tipoCodigo,
            destinatarioEmail,
            codigoPuro);

        return Task.CompletedTask;
    }
}