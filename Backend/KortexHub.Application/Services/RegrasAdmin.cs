using KortexHub.Domain.Entities;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.Services;

/// <summary>Regras que dependem de outros usuários e por isso não cabem na entidade.</summary>
public static class RegrasAdmin
{
    /// <summary>
    /// RN41: deve existir sempre pelo menos um ADM ativo. Barra excluir, desativar ou
    /// rebaixar a conta quando ela é o último ADM ativo.
    /// </summary>
    public static async Task GarantirQueNaoEhUltimoAdminAsync(
        Usuario usuario,
        IUsuarioRepository usuarioRepository,
        CancellationToken cancellationToken = default)
    {
        if (!usuario.EhAdmin || !usuario.EstaAtivo)
        {
            return;
        }

        if (await usuarioRepository.ContarAdminsAtivosAsync(cancellationToken) <= 1)
        {
            throw new RegraNegocioException(
                "Esta é a última conta de ADM ativa. Promova outra conta a ADM antes de continuar.");
        }
    }
}
