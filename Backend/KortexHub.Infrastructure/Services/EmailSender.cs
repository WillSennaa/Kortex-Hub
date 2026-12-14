using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Common;
using KortexHub.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace KortexHub.Infrastructure.Services;

/// <summary>
/// Envio de e-mail ainda simulado. Em desenvolvimento, o código aparece no log para testes;
/// fora dele, o código NUNCA é escrito no log (quem lê os logs não pode trocar a senha de ninguém).
/// Substituir por um provedor real (SMTP, Resend, SendGrid etc.) antes de publicar.
/// </summary>
public class EmailSender : IEmailSender
{
    private readonly ILogger<EmailSender> _logger;
    private readonly bool _exibirCodigoNoLog;

    public EmailSender(ILogger<EmailSender> logger, bool exibirCodigoNoLog)
    {
        _logger = logger;
        _exibirCodigoNoLog = exibirCodigoNoLog;
    }

    public Task EnviarCodigoVerificacaoAsync(
        string destinatarioEmail,
        string codigoPuro,
        TipoCodigoVerificacao finalidade,
        CancellationToken cancellationToken = default)
    {
        if (_exibirCodigoNoLog)
        {
            _logger.LogInformation(
                "[DEV EMAIL] Destino: {Email} | Finalidade: {Finalidade} | Código: {Codigo}",
                destinatarioEmail,
                finalidade.ParaCodigo(),
                codigoPuro);
        }
        else
        {
            _logger.LogWarning(
                "Envio de e-mail não configurado: código de {Finalidade} não foi entregue.",
                finalidade.ParaCodigo());
        }

        return Task.CompletedTask;
    }
}
