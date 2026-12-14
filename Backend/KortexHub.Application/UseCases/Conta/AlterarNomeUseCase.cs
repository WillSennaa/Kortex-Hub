using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.DTOs.Conta;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Conta;

/// <summary>RF01 / UC04: altera nome e sobrenome. Não exige código, porque não mexe em credenciais.</summary>
public class AlterarNomeUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly TimeProvider _relogio;

    public AlterarNomeUseCase(IUsuarioRepository usuarioRepository, TimeProvider relogio)
    {
        _usuarioRepository = usuarioRepository;
        _relogio = relogio;
    }

    public async Task<UsuarioDto> ExecutarAsync(
        Guid usuarioId,
        AlterarNomeRequest request,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId, cancellationToken)
            ?? throw new NaoAutorizadoException("Sessão inválida.");

        usuario.AlterarNome(request.Nome, request.Sobrenome, _relogio.GetUtcNow().UtcDateTime);
        await _usuarioRepository.AtualizarAsync(usuario, cancellationToken);

        return UsuarioDto.De(usuario);
    }
}
