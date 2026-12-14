using KortexHub.Domain.Enums;

namespace KortexHub.Application.Interfaces.Services;

public interface IEmailSender
{
    Task EnviarCodigoVerificacaoAsync(
        string destinatarioEmail,
        string codigoPuro,
        TipoCodigoVerificacao finalidade,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// RN35: alguém tentou criar uma conta com um e-mail já cadastrado. A API responde ao
    /// cadastro como se nada tivesse acontecido e avisa só o dono do e-mail.
    /// </summary>
    Task EnviarAvisoCadastroExistenteAsync(
        string destinatarioEmail,
        CancellationToken cancellationToken = default);
}
