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

    public async Task<IReadOnlyList<Feedback>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default)
    {
        return await _context.Feedbacks
            .Where(f => f.UsuarioId == usuarioId)
            .OrderByDescending(f => f.DataEnvio)
            .ToListAsync(cancellationToken);
    }
}