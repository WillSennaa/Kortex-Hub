using KortexHub.Domain.Enums;
using KortexHub.Domain.Exceptions;

namespace KortexHub.Domain.Entities;

public class CodigoVerificacao
{
    /// <summary>RN05: o código expira em 15 minutos e cai após 5 tentativas erradas.</summary>
    public static readonly TimeSpan Validade = TimeSpan.FromMinutes(15);
    public const short MaxTentativas = 5;

    private CodigoVerificacao() { } // EF Core

    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public TipoCodigoVerificacao Finalidade { get; private set; }
    public string CodigoHash { get; private set; } = string.Empty;
    public string? NovoEmail { get; private set; }
    public short Tentativas { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public DateTime ExpiraEm { get; private set; }
    public DateTime? UsadoEm { get; private set; }

    public static CodigoVerificacao Criar(
        Guid usuarioId,
        TipoCodigoVerificacao finalidade,
        string codigoHash,
        string? novoEmail,
        DateTime agoraUtc)
    {
        // Mesma regra da constraint ck_codigo_novo_email.
        if ((finalidade == TipoCodigoVerificacao.TrocarEmail) != (novoEmail is not null))
        {
            throw new ValidacaoException("O novo e-mail é obrigatório só para a finalidade TROCAR_EMAIL.");
        }

        return new CodigoVerificacao
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            Finalidade = finalidade,
            CodigoHash = codigoHash,
            NovoEmail = novoEmail is null ? null : Usuario.NormalizarEmail(novoEmail),
            Tentativas = 0,
            CriadoEm = agoraUtc,
            ExpiraEm = agoraUtc.Add(Validade)
        };
    }

    public bool EstaValido(DateTime agoraUtc)
        => UsadoEm is null && ExpiraEm > agoraUtc && Tentativas < MaxTentativas;
}
