using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Enums;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.Services;

/// <summary>Confere e consome um código de verificação (RN05). Concentra a regra que antes estava copiada em 4 use cases.</summary>
public class VerificadorCodigo
{
    public const string MensagemCodigoInvalido = "Código de verificação inválido ou expirado.";

    private readonly ICodigoVerificacaoRepository _codigoRepository;
    private readonly ITokenHasher _tokenHasher;
    private readonly TimeProvider _relogio;

    public VerificadorCodigo(
        ICodigoVerificacaoRepository codigoRepository,
        ITokenHasher tokenHasher,
        TimeProvider relogio)
    {
        _codigoRepository = codigoRepository;
        _tokenHasher = tokenHasher;
        _relogio = relogio;
    }

    /// <summary>
    /// Confere o código mais recente da finalidade. Errou: soma uma tentativa.
    /// Acertou: marca como usado de forma atômica, então o mesmo código não vale duas vezes
    /// nem com pedidos simultâneos.
    /// </summary>
    /// <exception cref="ValidacaoException">Código inexistente, expirado, esgotado ou errado.</exception>
    public async Task<CodigoVerificacao> ValidarEConsumirAsync(
        Guid usuarioId,
        TipoCodigoVerificacao finalidade,
        string codigoInformado,
        CancellationToken cancellationToken = default)
    {
        var agoraUtc = _relogio.GetUtcNow().UtcDateTime;
        var codigo = await _codigoRepository.ObterValidoAsync(usuarioId, finalidade, agoraUtc, cancellationToken);

        if (codigo is null)
        {
            throw new ValidacaoException(MensagemCodigoInvalido);
        }

        if (!_tokenHasher.CodigoConfere(codigoInformado.Trim(), codigo.CodigoHash))
        {
            await _codigoRepository.IncrementarTentativasAsync(codigo.Id, cancellationToken);
            throw new ValidacaoException(MensagemCodigoInvalido);
        }

        if (!await _codigoRepository.ConsumirAsync(codigo.Id, agoraUtc, cancellationToken))
        {
            throw new ValidacaoException(MensagemCodigoInvalido);
        }

        return codigo;
    }
}
