using KortexHub.Domain.Entities;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Tests.Fakes;

public class RefreshTokenRepositoryFalso : IRefreshTokenRepository
{
    public List<RefreshToken> Tokens { get; } = [];

    public Task<RefreshToken?> ObterPorTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default)
        => Task.FromResult(Tokens.FirstOrDefault(t => t.TokenHash == tokenHash));

    public Task AdicionarAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default)
    {
        Tokens.Add(refreshToken);
        return Task.CompletedTask;
    }

    public Task<bool> RevogarSeAtivoAsync(Guid id, DateTime agoraUtc, CancellationToken cancellationToken = default)
    {
        var token = Tokens.FirstOrDefault(t => t.Id == id && t.RevogadoEm is null);
        if (token is null)
        {
            return Task.FromResult(false);
        }

        Reflexao.Definir<DateTime?>(token, nameof(RefreshToken.RevogadoEm), agoraUtc);
        return Task.FromResult(true);
    }

    public Task DefinirSubstitutoAsync(Guid id, Guid substitutoId, CancellationToken cancellationToken = default)
    {
        var token = Tokens.First(t => t.Id == id);
        Reflexao.Definir<Guid?>(token, nameof(RefreshToken.SubstituidoPor), substitutoId);
        return Task.CompletedTask;
    }

    public Task<int> RevogarTodosDoUsuarioAsync(Guid usuarioId, DateTime agoraUtc, CancellationToken cancellationToken = default)
    {
        var ativos = Tokens.Where(t => t.UsuarioId == usuarioId && t.RevogadoEm is null).ToList();
        foreach (var token in ativos)
        {
            Reflexao.Definir<DateTime?>(token, nameof(RefreshToken.RevogadoEm), agoraUtc);
        }

        return Task.FromResult(ativos.Count);
    }
}
