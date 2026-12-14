namespace KortexHub.Domain.Entities;

public class RefreshToken
{
    public const int TamanhoMaxDispositivo = 100;

    private RefreshToken() { } // EF Core

    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public string? Dispositivo { get; private set; }
    public DateTime CriadoEm { get; private set; }
    public DateTime ExpiraEm { get; private set; }
    public DateTime? RevogadoEm { get; private set; }
    public Guid? SubstituidoPor { get; private set; }

    public static RefreshToken Criar(Guid usuarioId, string tokenHash, string? dispositivo, DateTime agoraUtc, DateTime expiraEmUtc)
    {
        var dispositivoLimpo = string.IsNullOrWhiteSpace(dispositivo) ? null : dispositivo.Trim();
        if (dispositivoLimpo is { Length: > TamanhoMaxDispositivo })
        {
            dispositivoLimpo = dispositivoLimpo[..TamanhoMaxDispositivo];
        }

        return new RefreshToken
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            TokenHash = tokenHash,
            Dispositivo = dispositivoLimpo,
            CriadoEm = agoraUtc,
            ExpiraEm = expiraEmUtc
        };
    }

    public bool EstaAtivo(DateTime agoraUtc) => RevogadoEm is null && ExpiraEm > agoraUtc;

    /// <summary>
    /// Já foi trocado por outro na rotação. Se alguém apresentar este token de novo,
    /// é sinal de roubo (ADR-10).
    /// </summary>
    public bool FoiRotacionado => SubstituidoPor.HasValue;
}
