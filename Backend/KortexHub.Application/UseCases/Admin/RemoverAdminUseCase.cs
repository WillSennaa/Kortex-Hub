using KortexHub.Application.Services;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Admin;

/// <summary>UC16 A2/A3: a conta volta a ser COMUM; o último ADM ativo não pode perder o acesso.</summary>
public class RemoverAdminUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly VerificadorAdmin _verificadorAdmin;
    private readonly TimeProvider _relogio;

    public RemoverAdminUseCase(
        IUsuarioRepository usuarioRepository,
        VerificadorAdmin verificadorAdmin,
        TimeProvider relogio)
    {
        _usuarioRepository = usuarioRepository;
        _verificadorAdmin = verificadorAdmin;
        _relogio = relogio;
    }

    public async Task ExecutarAsync(
        Guid adminId,
        Guid usuarioAlvoId,
        CancellationToken cancellationToken = default)
    {
        await _verificadorAdmin.ObterAdminAtivoAsync(adminId, cancellationToken);

        var alvo = await _usuarioRepository.ObterPorIdAsync(usuarioAlvoId, cancellationToken)
            ?? throw new NaoEncontradoException("Usuário não encontrado.");

        await RegrasAdmin.GarantirQueNaoEhUltimoAdminAsync(alvo, _usuarioRepository, cancellationToken);

        alvo.RemoverAdmin(_relogio.GetUtcNow().UtcDateTime);
        await _usuarioRepository.AtualizarAsync(alvo, cancellationToken);
    }
}
