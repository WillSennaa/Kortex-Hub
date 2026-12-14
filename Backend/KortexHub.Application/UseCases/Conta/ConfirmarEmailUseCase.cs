using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.DTOs.Conta;
using KortexHub.Application.Services;
using KortexHub.Domain.Enums;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Conta;

public class ConfirmarEmailUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly VerificadorCodigo _verificadorCodigo;
    private readonly TimeProvider _relogio;

    public ConfirmarEmailUseCase(
        IUsuarioRepository usuarioRepository,
        VerificadorCodigo verificadorCodigo,
        TimeProvider relogio)
    {
        _usuarioRepository = usuarioRepository;
        _verificadorCodigo = verificadorCodigo;
        _relogio = relogio;
    }

    public async Task<UsuarioDto> ExecutarAsync(
        Guid usuarioId,
        ConfirmarEmailRequest request,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId, cancellationToken)
            ?? throw new NaoAutorizadoException("Sessão inválida.");

        if (usuario.EmailVerificado)
        {
            throw new ConflitoException("O e-mail já está confirmado.");
        }

        await _verificadorCodigo.ValidarEConsumirAsync(usuario.Id, TipoCodigoVerificacao.ConfirmarEmail, request.Codigo, cancellationToken);

        usuario.ConfirmarEmail(_relogio.GetUtcNow().UtcDateTime);
        await _usuarioRepository.AtualizarAsync(usuario, cancellationToken);

        return UsuarioDto.De(usuario);
    }
}
