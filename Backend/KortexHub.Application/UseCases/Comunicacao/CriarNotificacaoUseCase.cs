using KortexHub.Application.DTOs.Comunicacao;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Comunicacao;

public class CriarNotificacaoUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly INotificacaoSistemaRepository _notificacaoRepository;

    public CriarNotificacaoUseCase(
        IUsuarioRepository usuarioRepository,
        INotificacaoSistemaRepository notificacaoRepository)
    {
        _usuarioRepository = usuarioRepository;
        _notificacaoRepository = notificacaoRepository;
    }

    public async Task<NotificacaoSistema> ExecutarAsync(
        Guid adminId,
        CriarNotificacaoRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Titulo) || string.IsNullOrWhiteSpace(request.Conteudo))
        {
            throw new ArgumentException("Título e conteúdo da notificação são obrigatórios.");
        }

        var admin = await _usuarioRepository.ObterPorIdAsync(adminId, cancellationToken)
            ?? throw new KeyNotFoundException("Administrador não encontrado.");

        if (admin.Status != "ATIVO" || !string.Equals(admin.TipoUsuario, "ADMIN", StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException("Acesso restrito a administradores.");
        }

        var agoraUtc = DateTime.UtcNow;
        DateTime? expiracaoUtc = request.DataExpiracao.HasValue
            ? DateTime.SpecifyKind(request.DataExpiracao.Value, DateTimeKind.Utc)
            : null;

        if (expiracaoUtc.HasValue && expiracaoUtc.Value <= agoraUtc)
        {
            throw new ArgumentException("A data de expiração deve ser futura.");
        }

        var notificacao = new NotificacaoSistema
        {
            Id = Guid.NewGuid(),
            AdminId = admin.Id,
            Titulo = request.Titulo.Trim(),
            Conteudo = request.Conteudo.Trim(),
            CriadoEm = agoraUtc,
            ExpiraEm = expiracaoUtc
        };

        await _notificacaoRepository.AdicionarAsync(notificacao, cancellationToken);
        return notificacao;
    }
}