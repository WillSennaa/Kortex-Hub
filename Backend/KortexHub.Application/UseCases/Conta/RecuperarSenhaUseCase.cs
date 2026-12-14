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
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _relogio;

    public RecuperarSenhaUseCase(
        IUsuarioRepository usuarioRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        VerificadorCodigo verificadorCodigo,
        IUnitOfWork unitOfWork,
        TimeProvider relogio)
    {
        _usuarioRepository = usuarioRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _verificadorCodigo = verificadorCodigo;
        _unitOfWork = unitOfWork;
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

        // Fora da transação: a tentativa errada precisa continuar contada depois da exceção.
        await _verificadorCodigo.ValidarEConsumirAsync(usuario.Id, TipoCodigoVerificacao.RecuperarSenha, request.Codigo, cancellationToken);

        var agoraUtc = _relogio.GetUtcNow().UtcDateTime;
        var novoHash = _passwordHasher.GerarHash(request.NovaSenha);

        // Senha nova e sessões antigas derrubadas: tudo ou nada.
        await _unitOfWork.ExecutarEmTransacaoAsync(async ct =>
        {
            usuario.DefinirSenha(novoHash, agoraUtc);
            await _usuarioRepository.AtualizarAsync(usuario, ct);
            await _refreshTokenRepository.RevogarTodosDoUsuarioAsync(usuario.Id, agoraUtc, ct);
        }, cancellationToken);
    }
}
