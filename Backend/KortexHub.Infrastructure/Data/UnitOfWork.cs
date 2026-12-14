using KortexHub.Application.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace KortexHub.Infrastructure.Data;

/// <summary>
/// Transação do EF Core sobre o mesmo DbContext dos repositórios. Os SaveChanges e os
/// ExecuteUpdate feitos pelos repositórios dentro da operação entram nela automaticamente.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly KortexDbContext _context;

    public UnitOfWork(KortexDbContext context)
    {
        _context = context;
    }

    public Task ExecutarEmTransacaoAsync(
        Func<CancellationToken, Task> operacao,
        CancellationToken cancellationToken = default)
    {
        return ExecutarEmTransacaoAsync<bool>(async ct =>
        {
            await operacao(ct);
            return true;
        }, cancellationToken);
    }

    public async Task<T> ExecutarEmTransacaoAsync<T>(
        Func<CancellationToken, Task<T>> operacao,
        CancellationToken cancellationToken = default)
    {
        // Já existe uma transação aberta (um use case chamando outro): participa dela.
        if (_context.Database.CurrentTransaction is not null)
        {
            return await operacao(cancellationToken);
        }

        // A estratégia de execução é exigida pelo EF se um dia for ligado o retry automático
        // (EnableRetryOnFailure); sem ele, executa a operação uma única vez.
        var estrategia = _context.Database.CreateExecutionStrategy();

        return await estrategia.ExecuteAsync(async () =>
        {
            await using var transacao = await _context.Database.BeginTransactionAsync(cancellationToken);

            var resultado = await operacao(cancellationToken);

            // Sem o Commit, o Dispose da transação desfaz tudo (inclusive quando a operação lança exceção).
            await transacao.CommitAsync(cancellationToken);
            return resultado;
        });
    }
}
