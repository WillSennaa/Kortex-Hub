using KortexHub.Application.DTOs.Comunicacao;
using KortexHub.Application.Services;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Comunicacao;

/// <summary>UC15 A1: o ADM encerra um aviso ativo antes da validade.</summary>
public class EncerrarNotificacaoUseCase
{
    private readonly INotificacaoSistemaRepository _notificacaoRepository;
    private readonly VerificadorAdmin _verificadorAdmin;
    private readonly TimeProvider _relogio;

    public EncerrarNotificacaoUseCase(
        INotificacaoSistemaRepository notificacaoRepository,
        VerificadorAdmin verificadorAdmin,
        TimeProvider relogio)
    {
        _notificacaoRepository = notificacaoRepository;
        _verificadorAdmin = verificadorAdmin;
        _relogio = relogio;
    }

    public async Task<NotificacaoSistemaDto> ExecutarAsync(
        Guid adminId,
        Guid notificacaoId,
        CancellationToken cancellationToken = default)
    {
        await _verificadorAdmin.ObterAdminAtivoAsync(adminId, cancellationToken);

        var notificacao = await _notificacaoRepository.ObterPorIdAsync(notificacaoId, cancellationToken)
            ?? throw new NaoEncontradoException("Aviso não encontrado.");

        notificacao.Encerrar(_relogio.GetUtcNow().UtcDateTime);
        await _notificacaoRepository.AtualizarAsync(notificacao, cancellationToken);

        return NotificacaoSistemaDto.De(notificacao);
    }
}
