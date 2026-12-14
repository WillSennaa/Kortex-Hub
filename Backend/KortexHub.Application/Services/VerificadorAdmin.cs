using KortexHub.Domain.Entities;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.Services;

/// <summary>
/// INC4: além do papel no JWT (conferido pelo [Authorize(Roles = "ADMIN")]), confere no banco
/// se a conta ainda é ADM ativo. Um ADM rebaixado perde o acesso na hora, sem esperar o token vencer.
/// </summary>
public class VerificadorAdmin
{
    private readonly IUsuarioRepository _usuarioRepository;

    public VerificadorAdmin(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<Usuario> ObterAdminAtivoAsync(Guid adminId, CancellationToken cancellationToken = default)
    {
        var admin = await _usuarioRepository.ObterPorIdAsync(adminId, cancellationToken);

        if (admin is null || !admin.EstaAtivo || !admin.EhAdmin)
        {
            throw new AcessoNegadoException("Acesso restrito a administradores.");
        }

        return admin;
    }
}
