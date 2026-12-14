using KortexHub.Domain.Exceptions;

namespace KortexHub.Domain.Entities;

public class NotificacaoSistema
{
    private NotificacaoSistema() { } // EF Core

    public Guid Id { get; private set; }
    public Guid? AdminId { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string Conteudo { get; private set; } = string.Empty;
    public DateTime CriadoEm { get; private set; }
    public DateTime? ExpiraEm { get; private set; }

    public static NotificacaoSistema Criar(
        Guid adminId,
        string titulo,
        string conteudo,
        DateTime? expiraEmUtc,
        DateTime agoraUtc)
    {
        if (string.IsNullOrWhiteSpace(titulo) || string.IsNullOrWhiteSpace(conteudo))
        {
            throw new ValidacaoException("Título e conteúdo do aviso são obrigatórios.");
        }

        if (expiraEmUtc.HasValue && expiraEmUtc.Value <= agoraUtc)
        {
            throw new ValidacaoException("A data de expiração deve ser futura.");
        }

        return new NotificacaoSistema
        {
            Id = Guid.NewGuid(),
            AdminId = adminId,
            Titulo = titulo.Trim(),
            Conteudo = conteudo.Trim(),
            CriadoEm = agoraUtc,
            ExpiraEm = expiraEmUtc
        };
    }

    public bool EstaAtiva(DateTime agoraUtc) => ExpiraEm is null || ExpiraEm.Value > agoraUtc;

    /// <summary>UC15 A1: encerra o aviso antes da validade.</summary>
    public void Encerrar(DateTime agoraUtc)
    {
        if (!EstaAtiva(agoraUtc))
        {
            throw new ConflitoException("Este aviso já está encerrado.");
        }

        ExpiraEm = agoraUtc;
    }
}
