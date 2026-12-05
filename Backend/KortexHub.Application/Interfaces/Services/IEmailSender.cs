namespace KortexHub.Application.Interfaces.Services;

public interface IEmailSender
{
    Task EnviarCodigoVerificacaoAsync(
        string destinatarioEmail,
        string codigoPuro,
        string tipoCodigo,
        CancellationToken cancellationToken = default);
}