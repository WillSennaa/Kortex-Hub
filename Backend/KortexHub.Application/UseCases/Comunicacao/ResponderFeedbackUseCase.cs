using KortexHub.Application.DTOs.Comunicacao;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Comunicacao;

public class ResponderFeedbackUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IFeedbackRepository _feedbackRepository;

    public ResponderFeedbackUseCase(
        IUsuarioRepository usuarioRepository,
        IFeedbackRepository feedbackRepository)
    {
        _usuarioRepository = usuarioRepository;
        _feedbackRepository = feedbackRepository;
    }

    public async Task ExecutarAsync(
        Guid adminId,
        Guid feedbackId,
        ResponderFeedbackRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Resposta))
        {
            throw new ArgumentException("A resposta do feedback é obrigatória.");
        }

        var admin = await _usuarioRepository.ObterPorIdAsync(adminId, cancellationToken)
            ?? throw new KeyNotFoundException("Administrador não encontrado.");

        if (admin.Status != "ATIVO" || !string.Equals(admin.TipoUsuario, "ADMIN", StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException("Acesso restrito a administradores.");
        }

        var feedback = await _feedbackRepository.ObterPorIdAsync(feedbackId, cancellationToken)
            ?? throw new KeyNotFoundException("Feedback não encontrado.");

        feedback.AdminId = admin.Id;
        feedback.Resposta = request.Resposta.Trim();
        feedback.RespondidoEm = DateTime.UtcNow;

        await _feedbackRepository.AtualizarAsync(feedback, cancellationToken);
    }
}