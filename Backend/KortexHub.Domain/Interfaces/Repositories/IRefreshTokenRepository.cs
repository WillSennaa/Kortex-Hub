using KortexHub.Domain.Entities;

namespace KortexHub.Domain.Interfaces.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> ObterPorTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);
    Task AdicionarAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default);
    Task AtualizarAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default);
}