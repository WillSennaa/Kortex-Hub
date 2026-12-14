using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Application.Services;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Auth;

public class RefreshTokenUseCase
{
    private const string MensagemInvalido = "Refresh token inválido ou expirado.";

    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ITokenHasher _tokenHasher;
    private readonly EmissorSessao _emissorSessao;
    private readonly IUnitOfWork _unitOfWork;
    private readonly TimeProvider _relogio;

    public RefreshTokenUseCase(
        IUsuarioRepository usuarioRepository,
        IRefreshTokenRepository refreshTokenRepository,
        ITokenHasher tokenHasher,
        EmissorSessao emissorSessao,
        IUnitOfWork unitOfWork,
        TimeProvider relogio)
    {
        _usuarioRepository = usuarioRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _tokenHasher = tokenHasher;
        _emissorSessao = emissorSessao;
        _unitOfWork = unitOfWork;
        _relogio = relogio;
    }

    public async Task<AuthResponse> ExecutarAsync(
        RefreshTokenRequest request,
        CancellationToken cancellationToken = default)
    {
        var agoraUtc = _relogio.GetUtcNow().UtcDateTime;
        var tokenHash = _tokenHasher.HashRefreshToken(request.RefreshToken);
        var tokenSalvo = await _refreshTokenRepository.ObterPorTokenHashAsync(tokenHash, cancellationToken);

        if (tokenSalvo is null)
        {
            throw new NaoAutorizadoException(MensagemInvalido);
        }

        // ADR-10: um token já trocado na rotação voltou a ser usado. Ou o app dono dele
        // ou um ladrão tem uma cópia; não dá para saber qual, então todas as sessões caem.
        if (tokenSalvo.FoiRotacionado)
        {
            await _refreshTokenRepository.RevogarTodosDoUsuarioAsync(tokenSalvo.UsuarioId, agoraUtc, cancellationToken);
            throw new NaoAutorizadoException(MensagemInvalido);
        }

        if (!tokenSalvo.EstaAtivo(agoraUtc))
        {
            throw new NaoAutorizadoException(MensagemInvalido);
        }

        var usuario = await _usuarioRepository.ObterPorIdAsync(tokenSalvo.UsuarioId, cancellationToken);
        if (usuario is null || !usuario.EstaAtivo)
        {
            throw new NaoAutorizadoException(MensagemInvalido);
        }

        // Revogar o token antigo, criar o novo e ligar um ao outro: tudo ou nada.
        // Sem a transação, uma falha no meio deixaria o usuário sem token válido.
        var sessao = await _unitOfWork.ExecutarEmTransacaoAsync<SessaoEmitida?>(async ct =>
        {
            // Revogação condicional: se dois pedidos chegarem com o mesmo token,
            // só um passa; o outro é tratado como reuso logo abaixo.
            if (!await _refreshTokenRepository.RevogarSeAtivoAsync(tokenSalvo.Id, agoraUtc, ct))
            {
                return null;
            }

            var nova = await _emissorSessao.EmitirAsync(usuario, request.Dispositivo ?? tokenSalvo.Dispositivo, ct);
            await _refreshTokenRepository.DefinirSubstitutoAsync(tokenSalvo.Id, nova.RefreshTokenId, ct);
            return nova;
        }, cancellationToken);

        // Fora da transação de propósito: a exceção não pode desfazer a revogação geral.
        if (sessao is null)
        {
            await _refreshTokenRepository.RevogarTodosDoUsuarioAsync(usuario.Id, agoraUtc, cancellationToken);
            throw new NaoAutorizadoException(MensagemInvalido);
        }

        return sessao.Resposta;
    }
}
