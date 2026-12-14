using KortexHub.Domain.Enums;
using KortexHub.Domain.Exceptions;

namespace KortexHub.Domain.Entities;

public class Feedback
{
    private Feedback() { } // EF Core

    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public Guid? AdminId { get; private set; }
    public TipoFeedback Tipo { get; private set; }
    public string Mensagem { get; private set; } = string.Empty;
    public string? Resposta { get; private set; }
    public DateTime EnviadoEm { get; private set; }
    public DateTime? RespondidoEm { get; private set; }

    public bool FoiRespondido => RespondidoEm.HasValue;

    public static Feedback Criar(Guid usuarioId, TipoFeedback tipo, string mensagem, DateTime agoraUtc)
    {
        if (string.IsNullOrWhiteSpace(mensagem))
        {
            throw new ValidacaoException("A mensagem do feedback é obrigatória.");
        }

        return new Feedback
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            Tipo = tipo,
            Mensagem = mensagem.Trim(),
            EnviadoEm = agoraUtc
        };
    }

    /// <summary>Resposta e data são gravadas juntas (ck_feedback_resposta).</summary>
    public void Responder(Guid adminId, string resposta, DateTime agoraUtc)
    {
        if (string.IsNullOrWhiteSpace(resposta))
        {
            throw new ValidacaoException("A resposta do feedback é obrigatória.");
        }

        if (FoiRespondido)
        {
            throw new ConflitoException("Este feedback já foi respondido.");
        }

        AdminId = adminId;
        Resposta = resposta.Trim();
        RespondidoEm = agoraUtc;
    }
}
