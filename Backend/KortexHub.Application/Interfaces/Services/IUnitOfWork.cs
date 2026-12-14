namespace KortexHub.Application.Interfaces.Services;

/// <summary>
/// Agrupa várias gravações em uma transação: ou todas valem, ou nenhuma.
/// Use nos use cases que gravam em mais de um passo (ex.: trocar a senha e derrubar as sessões).
/// </summary>
/// <remarks>
/// Não coloque dentro da transação uma gravação que precisa sobreviver a um erro lançado logo depois,
/// como a tentativa errada de um código ou a revogação por reuso de refresh token: o erro desfaria a gravação.
/// </remarks>
public interface IUnitOfWork
{
    Task ExecutarEmTransacaoAsync(
        Func<CancellationToken, Task> operacao,
        CancellationToken cancellationToken = default);

    Task<T> ExecutarEmTransacaoAsync<T>(
        Func<CancellationToken, Task<T>> operacao,
        CancellationToken cancellationToken = default);
}
