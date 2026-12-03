using KortexHub.Domain.Entities;
using KortexHub.Domain.Interfaces.Repositories;
using KortexHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace KortexHub.Infrastructure.Repositories;

public class ChaveBackupRepository : IChaveBackupRepository
{
    private readonly KortexDbContext _context;

    public ChaveBackupRepository(KortexDbContext context)
    {
        _context = context;
    }

    public async Task<ChaveBackup?> ObterPorUsuarioIdAsync(Guid usuarioId, CancellationToken cancellationToken = default)
    {
        return await _context.ChavesBackup
            .FirstOrDefaultAsync(cb => cb.UsuarioId == usuarioId, cancellationToken);
    }

    public async Task AdicionarAsync(ChaveBackup chaveBackup, CancellationToken cancellationToken = default)
    {
        await _context.ChavesBackup.AddAsync(chaveBackup, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task AtualizarAsync(ChaveBackup chaveBackup, CancellationToken cancellationToken = default)
    {
        _context.ChavesBackup.Update(chaveBackup);
        await _context.SaveChangesAsync(cancellationToken);
    }
}