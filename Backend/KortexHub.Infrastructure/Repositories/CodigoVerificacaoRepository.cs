using KortexHub.Domain.Entities;
using KortexHub.Domain.Enums;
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

    public async Task<CodigoVerificacao?> ObterValidoAsync(
        Guid usuarioId,
        TipoCodigoVerificacao finalidade,
        DateTime agoraUtc,
        CancellationToken cancellationToken = default)
    {
        return await _context.CodigosVerificacao
            .AsNoTracking()
            .Where(c => c.UsuarioId == usuarioId
                     && c.Finalidade == finalidade
                     && c.UsadoEm == null
                     && c.ExpiraEm > agoraUtc
                     && c.Tentativas < CodigoVerificacao.MaxTentativas)
            .OrderByDescending(c => c.CriadoEm)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<int> ContarEmitidosDesdeAsync(
        Guid usuarioId,
        TipoCodigoVerificacao finalidade,
        DateTime desdeUtc,
        CancellationToken cancellationToken = default)
    {
        return await _context.CodigosVerificacao
            .CountAsync(c => c.UsuarioId == usuarioId && c.Finalidade == finalidade && c.CriadoEm >= desdeUtc, cancellationToken);
    }

    public async Task IncrementarTentativasAsync(Guid id, CancellationToken cancellationToken = default)
    {
        // Atômico; o "< MaxTentativas" respeita o CHECK tentativas BETWEEN 0 AND 5.
        await _context.CodigosVerificacao
            .Where(c => c.Id == id && c.Tentativas < CodigoVerificacao.MaxTentativas)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.Tentativas, c => (short)(c.Tentativas + 1)), cancellationToken);
    }

    public async Task<bool> ConsumirAsync(Guid id, DateTime agoraUtc, CancellationToken cancellationToken = default)
    {
        var linhas = await _context.CodigosVerificacao
            .Where(c => c.Id == id && c.UsadoEm == null)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.UsadoEm, (DateTime?)agoraUtc), cancellationToken);

        return linhas == 1;
    }

    public async Task InvalidarPendentesAsync(
        Guid usuarioId,
        TipoCodigoVerificacao finalidade,
        DateTime agoraUtc,
        CancellationToken cancellationToken = default)
    {
        await _context.CodigosVerificacao
            .Where(c => c.UsuarioId == usuarioId
                     && c.Finalidade == finalidade
                     && c.UsadoEm == null
                     && c.ExpiraEm > agoraUtc)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.ExpiraEm, agoraUtc), cancellationToken);
    }
}
