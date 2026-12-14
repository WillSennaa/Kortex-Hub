using KortexHub.Domain.Entities;

namespace KortexHub.Domain.Interfaces.Repositories;

public interface IFeedbackRepository
{
    Task AdicionarAsync(Feedback feedback, CancellationToken cancellationToken = default);
    Task<Feedback?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Feedback>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default);

    /// <summary>Quantos feedbacks o usuário enviou a partir de <paramref name="desdeUtc"/> (RN42).</summary>
    Task<int> ContarEnviadosDesdeAsync(Guid usuarioId, DateTime desdeUtc, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lista para a área de ADM, do mais antigo ao mais novo (fila de atendimento).
    /// respondidos: null = todos, false = pendentes, true = respondidos.
    /// </summary>
    Task<IReadOnlyList<Feedback>> ListarAsync(
        bool? respondidos,
        int pagina,
        int tamanhoPagina,
        CancellationToken cancellationToken = default);

    Task AtualizarAsync(Feedback feedback, CancellationToken cancellationToken = default);
}
