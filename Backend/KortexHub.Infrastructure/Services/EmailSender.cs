using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Common;
using KortexHub.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace KortexHub.Infrastructure.Services;

/// <summary>
/// Envio de e-mail ainda simulado. Em desenvolvimento, o código aparece no log para testes;
/// fora dele, o código NUNCA é escrito no log (quem lê os logs não pode trocar a senha de ninguém).
/// Substituir por um provedor real (SMTP, Resend, SendGrid etc.) antes de publicar.
/// Ao fazer isso, envie em segundo plano (fila): se o cadastro esperar o envio do aviso de
/// e-mail existente, o tempo de resposta volta a revelar quais e-mails estão cadastrados (RN35).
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

    public Task EnviarAvisoCadastroExistenteAsync(
        string destinatarioEmail,
        CancellationToken cancellationToken = default)
    {
        if (_exibirCodigoNoLog)
        {
            _logger.LogInformation(
                "[DEV EMAIL] Destino: {Email} | Aviso: tentaram criar uma conta com este e-mail. Se foi você, entre ou recupere a senha.",
                destinatarioEmail);
        }
        else
        {
            _logger.LogWarning("Envio de e-mail não configurado: aviso de cadastro com e-mail existente não foi entregue.");
        }

        return Task.CompletedTask;
    }
}
