using KortexHub.Domain.Entities;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Tests.Fakes;

public class UsuarioRepositoryFalso : IUsuarioRepository
{
    public List<Usuario> Usuarios { get; } = [];
    public int Atualizacoes { get; private set; }

    public Task<Usuario?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Usuarios.FirstOrDefault(u => u.Id == id));

    public Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizado = Usuario.NormalizarEmail(email);
        return Task.FromResult(Usuarios.FirstOrDefault(u => u.Email == normalizado));
    }

    public Task<bool> ExisteEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalizado = Usuario.NormalizarEmail(email);
        return Task.FromResult(Usuarios.Any(u => u.Email == normalizado));
    }

    public Task<IReadOnlyList<Usuario>> ListarAdminsAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Usuario>>(Usuarios.Where(u => u.EhAdmin).ToList());

    public Task<int> ContarAdminsAtivosAsync(CancellationToken cancellationToken = default)
        => Task.FromResult(Usuarios.Count(u => u.EhAdmin && u.EstaAtivo));

    public Task<bool> AdicionarSeEmailLivreAsync(Usuario usuario, CancellationToken cancellationToken = default)
    {
        if (Usuarios.Any(u => u.Email == usuario.Email))
        {
            return Task.FromResult(false);
        }

        Usuarios.Add(usuario);
        return Task.FromResult(true);
    }

    public Task AtualizarAsync(Usuario usuario, CancellationToken cancellationToken = default)
    {
        Atualizacoes++;
        return Task.CompletedTask;
    }

    public Task RemoverAsync(Usuario usuario, CancellationToken cancellationToken = default)
    {
        Usuarios.Remove(usuario);
        return Task.CompletedTask;
    }
}
