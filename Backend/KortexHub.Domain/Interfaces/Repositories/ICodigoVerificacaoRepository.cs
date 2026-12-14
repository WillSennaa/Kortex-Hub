using KortexHub.Domain.Entities;
using KortexHub.Domain.Enums;

namespace KortexHub.Domain.Interfaces.Repositories;

public interface ICodigoVerificacaoRepository
{
    Task AdicionarAsync(CodigoVerificacao codigo, CancellationToken cancellationToken = default);

    /// <summary>Código mais recente da finalidade, ainda não usado, dentro da validade e com tentativas sobrando.</summary>
    Task<CodigoVerificacao?> ObterValidoAsync(
        Guid usuarioId,
        TipoCodigoVerificacao finalidade,
        DateTime agoraUtc,
        CancellationToken cancellationToken = default);

    /// <summary>Quantos códigos da finalidade foram emitidos para o usuário desde a data (limite por conta).</summary>
    Task<int> ContarEmitidosDesdeAsync(
        Guid usuarioId,
        TipoCodigoVerificacao finalidade,
        DateTime desdeUtc,
        CancellationToken cancellationToken = default);

    /// <summary>Soma 1 às tentativas erradas de forma atômica.</summary>
    Task IncrementarTentativasAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Marca como usado só se ainda não foi; retorna false se outro pedido o usou antes.</summary>
    Task<bool> ConsumirAsync(Guid id, DateTime agoraUtc, CancellationToken cancellationToken = default);

    /// <summary>Faz vencer os códigos pendentes da finalidade: só o código mais novo vale.</summary>
    Task InvalidarPendentesAsync(
        Guid usuarioId,
        TipoCodigoVerificacao finalidade,
        DateTime agoraUtc,
        CancellationToken cancellationToken = default);
}
