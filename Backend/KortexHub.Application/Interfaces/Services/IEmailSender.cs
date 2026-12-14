using KortexHub.Domain.Enums;

namespace KortexHub.Application.Interfaces.Services;

public interface IEmailSender
{
    Task EnviarCodigoVerificacaoAsync(
        string destinatarioEmail,
        string codigoPuro,
        TipoCodigoVerificacao finalidade,
        CancellationToken cancellationToken = default);
}
