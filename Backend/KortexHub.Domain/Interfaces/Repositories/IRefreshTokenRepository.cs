using KortexHub.Domain.Entities;

namespace KortexHub.Domain.Interfaces.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> ObterPorTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);
    Task AdicionarAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default);

    /// <summary>
    /// Revoga o token só se ele ainda estiver ativo, numa única instrução no banco.
    /// Retorna false se outro pedido já o revogou (uso duplo ou concorrente).
    /// </summary>
    Task<bool> RevogarSeAtivoAsync(Guid id, DateTime agoraUtc, CancellationToken cancellationToken = default);

    /// <summary>Liga o token revogado ao que o substituiu na rotação (ADR-10).</summary>
    Task DefinirSubstitutoAsync(Guid id, Guid substitutoId, CancellationToken cancellationToken = default);

    /// <summary>Encerra todas as sessões do usuário (troca de senha, roubo detectado, desativação).</summary>
    Task<int> RevogarTodosDoUsuarioAsync(Guid usuarioId, DateTime agoraUtc, CancellationToken cancellationToken = default);
}
