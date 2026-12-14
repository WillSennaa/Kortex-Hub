using KortexHub.Domain.Entities;

namespace KortexHub.Domain.Interfaces.Repositories;

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<bool> ExisteEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Usuario>> ListarAdminsAsync(CancellationToken cancellationToken = default);
    Task<int> ContarAdminsAtivosAsync(CancellationToken cancellationToken = default);
    /// <summary>
    /// Grava o usuário se o e-mail ainda estiver livre (RN01). Devolve false, sem lançar exceção,
    /// se o e-mail já existir, inclusive quando dois cadastros iguais chegam ao mesmo tempo.
    /// </summary>
    Task<bool> AdicionarSeEmailLivreAsync(Usuario usuario, CancellationToken cancellationToken = default);
    Task AtualizarAsync(Usuario usuario, CancellationToken cancellationToken = default);
    Task RemoverAsync(Usuario usuario, CancellationToken cancellationToken = default);
}
