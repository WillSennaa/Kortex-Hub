using KortexHub.Application.DTOs.Comunicacao;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Comunicacao;

/// <summary>UC12: "Meus feedbacks", com as respostas dos ADMs.</summary>
public class ListarMeusFeedbacksUseCase
{
    private readonly IFeedbackRepository _feedbackRepository;

    public ListarMeusFeedbacksUseCase(IFeedbackRepository feedbackRepository)
    {
        _feedbackRepository = feedbackRepository;
    }

    public async Task<IReadOnlyList<FeedbackDto>> ExecutarAsync(
        Guid usuarioId,
        CancellationToken cancellationToken = default)
    {
        var feedbacks = await _feedbackRepository.ListarPorUsuarioAsync(usuarioId, cancellationToken);
        return feedbacks.Select(FeedbackDto.De).ToList();
    }
}
