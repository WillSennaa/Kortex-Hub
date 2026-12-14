using KortexHub.Application.DTOs.Conta;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Application.Services;
using KortexHub.Domain.Enums;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Conta;

public class RecuperarSenhaUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly VerificadorCodigo _verificadorCodigo;
    private readonly TimeProvider _relogio;

    public RecuperarSenhaUseCase(
        IUsuarioRepository usuarioRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        VerificadorCodigo verificadorCodigo,
        TimeProvider relogio)
    {
        _usuarioRepository = usuarioRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _verificadorCodigo = verificadorCodigo;
        _relogio = relogio;
    }

    /// <summary>Define a nova senha e encerra todas as sessões. Depois o app faz login normalmente.</summary>
    public async Task ExecutarAsync(
        RecuperarSenhaRequest request,
        CancellationToken cancellationToken = default)
    {
        // Mesma mensagem do código errado, para não revelar se o e-mail existe.
        var usuario = await _usuarioRepository.ObterPorEmailAsync(request.Email, cancellationToken)
            ?? throw new ValidacaoException(VerificadorCodigo.MensagemCodigoInvalido);

        await _verificadorCodigo.ValidarEConsumirAsync(usuario.Id, TipoCodigoVerificacao.RecuperarSenha, request.Codigo, cancellationToken);

        var agoraUtc = _relogio.GetUtcNow().UtcDateTime;
        usuario.DefinirSenha(_passwordHasher.GerarHash(request.NovaSenha), agoraUtc);
        await _usuarioRepository.AtualizarAsync(usuario, cancellationToken);

        await _refreshTokenRepository.RevogarTodosDoUsuarioAsync(usuario.Id, agoraUtc, cancellationToken);
    }
}
