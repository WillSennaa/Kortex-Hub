namespace KortexHub.Tests.Fakes;

/// <summary>Relógio controlado pelo teste.</summary>
public class RelogioFalso : TimeProvider
{
    private DateTimeOffset _agora;

    public RelogioFalso(DateTimeOffset? inicio = null)
    {
        _agora = inicio ?? new DateTimeOffset(2026, 12, 14, 12, 0, 0, TimeSpan.Zero);
    }

    public DateTime AgoraUtc => _agora.UtcDateTime;

    public override DateTimeOffset GetUtcNow() => _agora;

    public void Avancar(TimeSpan tempo) => _agora = _agora.Add(tempo);
}
