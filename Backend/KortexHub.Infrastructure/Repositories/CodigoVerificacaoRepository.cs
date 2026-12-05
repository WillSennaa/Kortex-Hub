using KortexHub.Domain.Entities;
using KortexHub.Domain.Interfaces.Repositories;
using KortexHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace KortexHub.Infrastructure.Repositories;

public class CodigoVerificacaoRepository : ICodigoVerificacaoRepository
{
    private readonly KortexDbContext _context;

    public CodigoVerificacaoRepository(KortexDbContext context)
    {
        _context = context;
    }

    public async Task AdicionarAsync(CodigoVerificacao codigo, CancellationToken cancellationToken = default)
    {
        await _context.CodigosVerificacao.AddAsync(codigo, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<CodigoVerificacao?> ObterValidoAsync(Guid usuarioId, string finalidade, CancellationToken cancellationToken = default)
    {
        var agoraUtc = DateTime.UtcNow;

        return await _context.CodigosVerificacao
            .Where(c => c.UsuarioId == usuarioId
                     && c.Finalidade == finalidade
                     && c.UsadoEm == null
                     && c.ExpiraEm > agoraUtc
                     && c.Tentativas < 5)
            .OrderByDescending(c => c.CriadoEm)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AtualizarAsync(CodigoVerificacao codigo, CancellationToken cancellationToken = default)
    {
        _context.CodigosVerificacao.Update(codigo);
        await _context.SaveChangesAsync(cancellationToken);
    }
}