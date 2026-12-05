using KortexHub.Application.DTOs.Comunicacao;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Comunicacao;

public class CriarFeedbackUseCase
{
    private readonly IFeedbackRepository _feedbackRepository;

    public CriarFeedbackUseCase(IFeedbackRepository feedbackRepository)
    {
        _feedbackRepository = feedbackRepository;
    }

    public async Task<FeedbackDto> ExecutarAsync(
        Guid usuarioId,
        CriarFeedbackRequest request,
        CancellationToken cancellationToken = default)
    {
        var tipoNormalizado = request.Tipo.Trim().ToUpperInvariant();

        var feedback = new Feedback
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuarioId,
            AdminId = null,
            Tipo = tipoNormalizado,
            Mensagem = request.Mensagem.Trim(),
            Resposta = null,
            EnviadoEm = DateTime.UtcNow,
            RespondidoEm = null
        };

        await _feedbackRepository.AdicionarAsync(feedback, cancellationToken);

        return new FeedbackDto(
            feedback.Id,
            feedback.UsuarioId,
            feedback.Tipo,
            feedback.Mensagem,
            feedback.EnviadoEm,
            feedback.RespondidoEm,
            feedback.Resposta
        );
    }
}