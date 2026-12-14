using KortexHub.Application.DTOs.Admin;
using KortexHub.Application.Services;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Admin;

public class ListarAdministradoresUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly VerificadorAdmin _verificadorAdmin;

    public ListarAdministradoresUseCase(IUsuarioRepository usuarioRepository, VerificadorAdmin verificadorAdmin)
    {
        _usuarioRepository = usuarioRepository;
        _verificadorAdmin = verificadorAdmin;
    }

    public async Task<IReadOnlyList<AdministradorDto>> ExecutarAsync(
        Guid adminId,
        CancellationToken cancellationToken = default)
    {
        await _verificadorAdmin.ObterAdminAtivoAsync(adminId, cancellationToken);

        var admins = await _usuarioRepository.ListarAdminsAsync(cancellationToken);
        return admins.Select(AdministradorDto.De).ToList();
    }
}
