using KortexHub.Domain.Entities;
using KortexHub.Domain.Interfaces.Repositories;
using KortexHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace KortexHub.Infrastructure.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly KortexDbContext _context;

    public RefreshTokenRepository(KortexDbContext context)
    {
        _context = context;
    }

    public async Task<RefreshToken?> ObterPorTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
    {
        return await _context.RefreshTokens
            .AsNoTracking()
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, cancellationToken);
    }

    public async Task AdicionarAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
    {
        await _context.RefreshTokens.AddAsync(refreshToken, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> RevogarSeAtivoAsync(Guid id, DateTime agoraUtc, CancellationToken cancellationToken = default)
    {
        // UPDATE ... WHERE id = @id AND revogado_em IS NULL: o banco garante que só um pedido vence.
        var linhas = await _context.RefreshTokens
            .Where(rt => rt.Id == id && rt.RevogadoEm == null)
            .ExecuteUpdateAsync(s => s.SetProperty(rt => rt.RevogadoEm, (DateTime?)agoraUtc), cancellationToken);

        return linhas == 1;
    }

    public async Task DefinirSubstitutoAsync(Guid id, Guid substitutoId, CancellationToken cancellationToken = default)
    {
        await _context.RefreshTokens
            .Where(rt => rt.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(rt => rt.SubstituidoPor, (Guid?)substitutoId), cancellationToken);
    }

    public async Task<int> RevogarTodosDoUsuarioAsync(Guid usuarioId, DateTime agoraUtc, CancellationToken cancellationToken = default)
    {
        return await _context.RefreshTokens
            .Where(rt => rt.UsuarioId == usuarioId && rt.RevogadoEm == null)
            .ExecuteUpdateAsync(s => s.SetProperty(rt => rt.RevogadoEm, (DateTime?)agoraUtc), cancellationToken);
    }
}
