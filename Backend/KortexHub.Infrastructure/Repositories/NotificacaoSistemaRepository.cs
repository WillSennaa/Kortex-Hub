using KortexHub.Domain.Entities;
using KortexHub.Domain.Interfaces.Repositories;
using KortexHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace KortexHub.Infrastructure.Repositories;

public class NotificacaoSistemaRepository : INotificacaoSistemaRepository
{
    private readonly KortexDbContext _context;

    public NotificacaoSistemaRepository(KortexDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<NotificacaoSistema>> ListarAtivasAsync(DateTime dataReferenciaUtc, CancellationToken cancellationToken = default)
    {
        return await _context.NotificacoesSistema
            .Where(n => n.DataExpiracao == null || n.DataExpiracao > dataReferenciaUtc)
            .OrderByDescending(n => n.DataCriacao)
            .ToListAsync(cancellationToken);
    }

    public async Task AdicionarAsync(NotificacaoSistema notificacao, CancellationToken cancellationToken = default)
    {
        await _context.NotificacoesSistema.AddAsync(notificacao, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
}