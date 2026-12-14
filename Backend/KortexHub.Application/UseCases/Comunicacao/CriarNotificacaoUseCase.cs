using KortexHub.Application.DTOs.Comunicacao;
using KortexHub.Application.Services;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Comunicacao;

public class CriarNotificacaoUseCase
{
    private readonly INotificacaoSistemaRepository _notificacaoRepository;
    private readonly VerificadorAdmin _verificadorAdmin;
    private readonly TimeProvider _relogio;

    public CriarNotificacaoUseCase(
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
        CriarNotificacaoRequest request,
        CancellationToken cancellationToken = default)
    {
        var admin = await _verificadorAdmin.ObterAdminAtivoAsync(adminId, cancellationToken);

        var notificacao = NotificacaoSistema.Criar(
            admin.Id,
            request.Titulo,
            request.Conteudo,
            request.DataExpiracao?.UtcDateTime, // respeita o fuso enviado pelo app
            _relogio.GetUtcNow().UtcDateTime);

        await _notificacaoRepository.AdicionarAsync(notificacao, cancellationToken);
        return NotificacaoSistemaDto.De(notificacao);
    }
}
