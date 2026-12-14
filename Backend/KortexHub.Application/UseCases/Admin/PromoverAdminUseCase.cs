using KortexHub.Application.DTOs.Admin;
using KortexHub.Application.Services;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Admin;

/// <summary>UC16: promove uma conta já existente a ADM. O novo perfil vale a partir da próxima renovação do token (RN41).</summary>
public class PromoverAdminUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly VerificadorAdmin _verificadorAdmin;
    private readonly TimeProvider _relogio;

    public PromoverAdminUseCase(
        IUsuarioRepository usuarioRepository,
        VerificadorAdmin verificadorAdmin,
        TimeProvider relogio)
    {
        _usuarioRepository = usuarioRepository;
        _verificadorAdmin = verificadorAdmin;
        _relogio = relogio;
    }

    public async Task<AdministradorDto> ExecutarAsync(
        Guid adminId,
        PromoverAdminRequest request,
        CancellationToken cancellationToken = default)
    {
        await _verificadorAdmin.ObterAdminAtivoAsync(adminId, cancellationToken);

        var alvo = await _usuarioRepository.ObterPorEmailAsync(request.Email, cancellationToken)
            ?? throw new NaoEncontradoException("Não existe conta com este e-mail. A pessoa precisa se cadastrar antes.");

        alvo.PromoverAAdmin(_relogio.GetUtcNow().UtcDateTime);
        await _usuarioRepository.AtualizarAsync(alvo, cancellationToken);

        return AdministradorDto.De(alvo);
    }
}
