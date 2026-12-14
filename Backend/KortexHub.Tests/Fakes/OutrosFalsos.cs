using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Enums;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Tests.Fakes;

public record EmailEnviado(string Destino, string Codigo, TipoCodigoVerificacao Finalidade);

public class EmailSenderFalso : IEmailSender
{
    public List<EmailEnviado> Enviados { get; } = [];
    public List<string> AvisosCadastroExistente { get; } = [];

    public Task EnviarCodigoVerificacaoAsync(
        string destinatarioEmail,
        string codigoPuro,
        TipoCodigoVerificacao finalidade,
        CancellationToken cancellationToken = default)
    {
        Enviados.Add(new EmailEnviado(destinatarioEmail, codigoPuro, finalidade));
        return Task.CompletedTask;
    }

    public Task EnviarAvisoCadastroExistenteAsync(string destinatarioEmail, CancellationToken cancellationToken = default)
    {
        AvisosCadastroExistente.Add(destinatarioEmail);
        return Task.CompletedTask;
    }
}

/// <summary>
/// Executa a operação direto, sem banco. Só conta quantas transações foram abertas:
/// o "tudo ou nada" de verdade depende do Postgres e não é testado aqui.
/// </summary>
public class UnitOfWorkFalso : IUnitOfWork
{
    public int Transacoes { get; private set; }

    public Task ExecutarEmTransacaoAsync(Func<CancellationToken, Task> operacao, CancellationToken cancellationToken = default)
    {
        Transacoes++;
        return operacao(cancellationToken);
    }

    public Task<T> ExecutarEmTransacaoAsync<T>(Func<CancellationToken, Task<T>> operacao, CancellationToken cancellationToken = default)
    {
        Transacoes++;
        return operacao(cancellationToken);
    }
}

public class ChaveBackupRepositoryFalso : IChaveBackupRepository
{
    public List<ChaveBackup> Chaves { get; } = [];

    public Task<ChaveBackup?> ObterPorUsuarioIdAsync(Guid usuarioId, CancellationToken cancellationToken = default)
        => Task.FromResult(Chaves.FirstOrDefault(c => c.UsuarioId == usuarioId));

    public Task AdicionarAsync(ChaveBackup chaveBackup, CancellationToken cancellationToken = default)
    {
        Chaves.Add(chaveBackup);
        return Task.CompletedTask;
    }

    public Task AtualizarAsync(ChaveBackup chaveBackup, CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}

public class FeedbackRepositoryFalso : IFeedbackRepository
{
    public List<Feedback> Feedbacks { get; } = [];

    public Task AdicionarAsync(Feedback feedback, CancellationToken cancellationToken = default)
    {
        Feedbacks.Add(feedback);
        return Task.CompletedTask;
    }

    public Task<Feedback?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Feedbacks.FirstOrDefault(f => f.Id == id));

    public Task<int> ContarEnviadosDesdeAsync(Guid usuarioId, DateTime desdeUtc, CancellationToken cancellationToken = default)
        => Task.FromResult(Feedbacks.Count(f => f.UsuarioId == usuarioId && f.EnviadoEm >= desdeUtc));

    public Task<IReadOnlyList<Feedback>> ListarPorUsuarioAsync(Guid usuarioId, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<Feedback>>(Feedbacks.Where(f => f.UsuarioId == usuarioId).ToList());

    public Task<IReadOnlyList<Feedback>> ListarAsync(bool? respondidos, int pagina, int tamanhoPagina, CancellationToken cancellationToken = default)
    {
        var lista = Feedbacks
            .Where(f => respondidos is null || f.FoiRespondido == respondidos)
            .OrderBy(f => f.EnviadoEm)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToList();

        return Task.FromResult<IReadOnlyList<Feedback>>(lista);
    }

    public Task AtualizarAsync(Feedback feedback, CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}

public class NotificacaoRepositoryFalso : INotificacaoSistemaRepository
{
    public List<NotificacaoSistema> Notificacoes { get; } = [];

    public Task<IReadOnlyList<NotificacaoSistema>> ListarAtivasAsync(DateTime dataReferenciaUtc, CancellationToken cancellationToken = default)
        => Task.FromResult<IReadOnlyList<NotificacaoSistema>>(Notificacoes.Where(n => n.EstaAtiva(dataReferenciaUtc)).ToList());

    public Task<NotificacaoSistema?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(Notificacoes.FirstOrDefault(n => n.Id == id));

    public Task AdicionarAsync(NotificacaoSistema notificacao, CancellationToken cancellationToken = default)
    {
        Notificacoes.Add(notificacao);
        return Task.CompletedTask;
    }

    public Task AtualizarAsync(NotificacaoSistema notificacao, CancellationToken cancellationToken = default)
        => Task.CompletedTask;
}
