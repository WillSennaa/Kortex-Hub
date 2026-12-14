using KortexHub.Application.DTOs.Auth;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Conta;

/// <summary>RF01 / UC04: dados atuais da conta logada (tela Meus Dados).</summary>
public class ObterContaUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;

    public ObterContaUseCase(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<UsuarioDto> ExecutarAsync(Guid usuarioId, CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId, cancellationToken)
            ?? throw new NaoAutorizadoException("Sessão inválida.");

        return UsuarioDto.De(usuario);
    }
}
