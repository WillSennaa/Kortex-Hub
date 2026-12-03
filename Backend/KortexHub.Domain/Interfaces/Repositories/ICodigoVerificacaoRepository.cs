using KortexHub.Domain.Entities;

namespace KortexHub.Domain.Interfaces.Repositories;

public interface ICodigoVerificacaoRepository
{
    Task AdicionarAsync(CodigoVerificacao codigo, CancellationToken cancellationToken = default);
    Task<CodigoVerificacao?> ObterValidoAsync(Guid usuarioId, string tipo, CancellationToken cancellationToken = default);
    Task AtualizarAsync(CodigoVerificacao codigo, CancellationToken cancellationToken = default);
}