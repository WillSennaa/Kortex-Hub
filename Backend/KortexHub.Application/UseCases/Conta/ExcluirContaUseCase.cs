using KortexHub.Application.DTOs.Conta;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Application.Services;
using KortexHub.Domain.Enums;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Conta;

public class ExcluirContaUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly VerificadorCodigo _verificadorCodigo;

    public ExcluirContaUseCase(
        IUsuarioRepository usuarioRepository,
        IPasswordHasher passwordHasher,
        VerificadorCodigo verificadorCodigo)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
        _verificadorCodigo = verificadorCodigo;
    }

    /// <summary>RN34: apaga a conta; o ON DELETE CASCADE leva tokens, códigos, chave de backup e feedbacks.</summary>
    public async Task ExecutarAsync(
        Guid usuarioId,
        ExcluirContaRequest request,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId, cancellationToken)
            ?? throw new NaoAutorizadoException("Sessão inválida.");

        if (!_passwordHasher.Verificar(request.SenhaAtual, usuario.SenhaHash))
        {
            throw new ValidacaoException("Senha atual incorreta.");
        }

        // UC05 A2 / RN41: confere antes de gastar o código.
        await RegrasAdmin.GarantirQueNaoEhUltimoAdminAsync(usuario, _usuarioRepository, cancellationToken);

        await _verificadorCodigo.ValidarEConsumirAsync(usuario.Id, TipoCodigoVerificacao.ExcluirConta, request.Codigo, cancellationToken);

        await _usuarioRepository.RemoverAsync(usuario, cancellationToken);
    }
}
