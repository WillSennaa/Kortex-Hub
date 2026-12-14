using KortexHub.Application.DTOs.Conta;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Application.Services;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Conta;

/// <summary>
/// UC04 A2: desativa a conta (status INATIVO) e encerra as sessões. É reversível:
/// entrar de novo com e-mail e senha reativa a conta (RN34).
/// </summary>
public class DesativarContaUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly TimeProvider _relogio;

    public DesativarContaUseCase(
        IUsuarioRepository usuarioRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        TimeProvider relogio)
    {
        _usuarioRepository = usuarioRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _relogio = relogio;
    }

    public async Task ExecutarAsync(
        Guid usuarioId,
        DesativarContaRequest request,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId, cancellationToken)
            ?? throw new NaoAutorizadoException("Sessão inválida.");

        if (!_passwordHasher.Verificar(request.SenhaAtual, usuario.SenhaHash))
        {
            throw new ValidacaoException("Senha atual incorreta.");
        }

        await RegrasAdmin.GarantirQueNaoEhUltimoAdminAsync(usuario, _usuarioRepository, cancellationToken);

        var agoraUtc = _relogio.GetUtcNow().UtcDateTime;
        usuario.Desativar(agoraUtc);
        await _usuarioRepository.AtualizarAsync(usuario, cancellationToken);

        await _refreshTokenRepository.RevogarTodosDoUsuarioAsync(usuario.Id, agoraUtc, cancellationToken);
    }
}
