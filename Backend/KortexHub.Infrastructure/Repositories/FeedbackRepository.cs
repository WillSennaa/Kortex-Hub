using KortexHub.Domain.Entities;
using KortexHub.Domain.Interfaces.Repositories;
using KortexHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace KortexHub.Infrastructure.Repositories;

public class FeedbackRepository : IFeedbackRepository
{
    private readonly KortexDbContext _context;

    public FeedbackRepository(KortexDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(Feedback feedback, CancellationToken cancellationToken = default)
    {
        await _context.Feedbacks.AddAsync(feedback, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Feedback?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Feedbacks
            .FirstOrDefaultAsync(f => f.Id == id, cancellationToken);
    }

    public async Task<int> ContarEnviadosDesdeAsync(
        Guid usuarioId,
        DateTime desdeUtc,
        CancellationToken cancellationToken = default)
    {
        return await _context.Feedbacks
            .CountAsync(f => f.UsuarioId == usuarioId && f.EnviadoEm >= desdeUtc, cancellationToken);
    }

    public async Task<IReadOnlyList<Feedback>> ListarPorUsuarioAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Feedbacks
            .AsNoTracking()
            .Where(f => f.UsuarioId == usuarioId)
            .OrderByDescending(f => f.EnviadoEm)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Feedback>> ListarAsync(
        bool? respondidos,
        int pagina,
        int tamanhoPagina,
        CancellationToken cancellationToken = default)
    {
        var consulta = _context.Feedbacks.AsNoTracking();

        if (respondidos == true)
        {
            consulta = consulta.Where(f => f.RespondidoEm != null);
        }
        else if (respondidos == false)
        {
            consulta = consulta.Where(f => f.RespondidoEm == null); // usa ix_feedbacks_pendentes
        }

        return await consulta
            .OrderBy(f => f.EnviadoEm)
            .ThenBy(f => f.Id)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync(cancellationToken);
    }

    public async Task AtualizarAsync(Feedback feedback, CancellationToken cancellationToken = default)
    {
        _context.Feedbacks.Update(feedback);
        await _context.SaveChangesAsync(cancellationToken);
    }
}
