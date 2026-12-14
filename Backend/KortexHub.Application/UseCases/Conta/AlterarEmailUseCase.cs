using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.DTOs.Conta;
using KortexHub.Application.Services;
using KortexHub.Domain.Enums;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Conta;

public class AlterarEmailUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly VerificadorCodigo _verificadorCodigo;
    private readonly TimeProvider _relogio;

    public AlterarEmailUseCase(
        IUsuarioRepository usuarioRepository,
        VerificadorCodigo verificadorCodigo,
        TimeProvider relogio)
    {
        _usuarioRepository = usuarioRepository;
        _verificadorCodigo = verificadorCodigo;
        _relogio = relogio;
    }

    /// <summary>
    /// O código foi enviado ao e-mail novo, então acertá-lo prova que a pessoa controla
    /// esse endereço; por isso ele já fica marcado como verificado.
    /// </summary>
    public async Task<UsuarioDto> ExecutarAsync(
        Guid usuarioId,
        AlterarEmailRequest request,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId, cancellationToken)
            ?? throw new NaoAutorizadoException("Sessão inválida.");

        var codigo = await _verificadorCodigo.ValidarEConsumirAsync(
            usuario.Id,
            TipoCodigoVerificacao.TrocarEmail,
            request.Codigo,
            cancellationToken);

        var novoEmail = codigo.NovoEmail!; // garantido por ck_codigo_novo_email

        // Outra conta pode ter usado o endereço depois que o código foi pedido.
        if (await _usuarioRepository.ExisteEmailAsync(novoEmail, cancellationToken))
        {
            throw new ConflitoException("Este e-mail já está em uso por outra conta.");
        }

        usuario.AlterarEmail(novoEmail, _relogio.GetUtcNow().UtcDateTime);
        await _usuarioRepository.AtualizarAsync(usuario, cancellationToken);

        return UsuarioDto.De(usuario);
    }
}
