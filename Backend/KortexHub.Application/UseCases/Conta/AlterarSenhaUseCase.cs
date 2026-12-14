using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.DTOs.Conta;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Application.Services;
using KortexHub.Domain.Enums;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Conta;

public class AlterarSenhaUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly VerificadorCodigo _verificadorCodigo;
    private readonly EmissorSessao _emissorSessao;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _relogio;

    public AlterarSenhaUseCase(
        IUsuarioRepository usuarioRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IPasswordHasher passwordHasher,
        VerificadorCodigo verificadorCodigo,
        EmissorSessao emissorSessao,
        IUnitOfWork unitOfWork,
        TimeProvider relogio)
    {
        _usuarioRepository = usuarioRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _passwordHasher = passwordHasher;
        _verificadorCodigo = verificadorCodigo;
        _emissorSessao = emissorSessao;
        _unitOfWork = unitOfWork;
        _relogio = relogio;
    }

    /// <summary>
    /// Troca a senha e derruba todas as sessões (inclusive as de quem roubou uma).
    /// Devolve uma sessão nova para o aparelho que fez a troca continuar logado.
    /// </summary>
    public async Task<AuthResponse> ExecutarAsync(
        Guid usuarioId,
        AlterarSenhaRequest request,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId, cancellationToken)
            ?? throw new NaoAutorizadoException("Sessão inválida.");

        // Fora da transação: a tentativa errada precisa continuar contada depois da exceção.
        await _verificadorCodigo.ValidarEConsumirAsync(usuario.Id, TipoCodigoVerificacao.TrocarSenha, request.Codigo, cancellationToken);

        var agoraUtc = _relogio.GetUtcNow().UtcDateTime;
        var novoHash = _passwordHasher.GerarHash(request.NovaSenha);

        // Senha nova, sessões antigas derrubadas e sessão nova: tudo ou nada.
        // Sem a transação, uma falha depois de gravar a senha deixaria as sessões antigas valendo.
        var sessao = await _unitOfWork.ExecutarEmTransacaoAsync(async ct =>
        {
            usuario.DefinirSenha(novoHash, agoraUtc);
            await _usuarioRepository.AtualizarAsync(usuario, ct);
            await _refreshTokenRepository.RevogarTodosDoUsuarioAsync(usuario.Id, agoraUtc, ct);
            return await _emissorSessao.EmitirAsync(usuario, request.Dispositivo, ct);
        }, cancellationToken);

        return sessao.Resposta;
    }
}
