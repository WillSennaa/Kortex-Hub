using KortexHub.Domain.Entities;
using KortexHub.Domain.Enums;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Tests.Fakes;

public class CodigoVerificacaoRepositoryFalso : ICodigoVerificacaoRepository
{
    public List<CodigoVerificacao> Codigos { get; } = [];

    public Task AdicionarAsync(CodigoVerificacao codigo, CancellationToken cancellationToken = default)
    {
        Codigos.Add(codigo);
        return Task.CompletedTask;
    }

    public Task<CodigoVerificacao?> ObterValidoAsync(
        Guid usuarioId,
        TipoCodigoVerificacao finalidade,
        DateTime agoraUtc,
        CancellationToken cancellationToken = default)
    {
        var codigo = Codigos
            .Where(c => c.UsuarioId == usuarioId && c.Finalidade == finalidade && c.EstaValido(agoraUtc))
            .OrderByDescending(c => c.CriadoEm)
            .FirstOrDefault();

        return Task.FromResult(codigo);
    }

    public Task<int> ContarEmitidosDesdeAsync(
        Guid usuarioId,
        TipoCodigoVerificacao finalidade,
        DateTime desdeUtc,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(Codigos.Count(c => c.UsuarioId == usuarioId && c.Finalidade == finalidade && c.CriadoEm >= desdeUtc));
    }

    public Task IncrementarTentativasAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var codigo = Codigos.First(c => c.Id == id);
        if (codigo.Tentativas < CodigoVerificacao.MaxTentativas)
        {
            Reflexao.Definir(codigo, nameof(CodigoVerificacao.Tentativas), (short)(codigo.Tentativas + 1));
        }

        return Task.CompletedTask;
    }

    public Task<bool> ConsumirAsync(Guid id, DateTime agoraUtc, CancellationToken cancellationToken = default)
    {
        var codigo = Codigos.FirstOrDefault(c => c.Id == id && c.UsadoEm is null);
        if (codigo is null)
        {
            return Task.FromResult(false);
        }

        Reflexao.Definir<DateTime?>(codigo, nameof(CodigoVerificacao.UsadoEm), agoraUtc);
        return Task.FromResult(true);
    }

    public Task InvalidarPendentesAsync(
        Guid usuarioId,
        TipoCodigoVerificacao finalidade,
        DateTime agoraUtc,
        CancellationToken cancellationToken = default)
    {
        foreach (var codigo in Codigos.Where(c => c.UsuarioId == usuarioId && c.Finalidade == finalidade && c.UsadoEm is null && c.ExpiraEm > agoraUtc))
        {
            Reflexao.Definir(codigo, nameof(CodigoVerificacao.ExpiraEm), agoraUtc);
        }

        return Task.CompletedTask;
    }
}
