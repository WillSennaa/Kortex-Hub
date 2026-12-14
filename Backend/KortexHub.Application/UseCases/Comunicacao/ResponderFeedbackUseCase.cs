using KortexHub.Application.DTOs.Comunicacao;
using KortexHub.Application.Services;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Comunicacao;

public class ResponderFeedbackUseCase
{
    private readonly IFeedbackRepository _feedbackRepository;
    private readonly VerificadorAdmin _verificadorAdmin;
    private readonly TimeProvider _relogio;

    public ResponderFeedbackUseCase(
        IFeedbackRepository feedbackRepository,
        VerificadorAdmin verificadorAdmin,
        TimeProvider relogio)
    {
        _feedbackRepository = feedbackRepository;
        _verificadorAdmin = verificadorAdmin;
        _relogio = relogio;
    }

    public async Task<FeedbackDto> ExecutarAsync(
        Guid adminId,
        Guid feedbackId,
        ResponderFeedbackRequest request,
        CancellationToken cancellationToken = default)
    {
        var admin = await _verificadorAdmin.ObterAdminAtivoAsync(adminId, cancellationToken);

        var feedback = await _feedbackRepository.ObterPorIdAsync(feedbackId, cancellationToken)
            ?? throw new NaoEncontradoException("Feedback não encontrado.");

        feedback.Responder(admin.Id, request.Resposta, _relogio.GetUtcNow().UtcDateTime);
        await _feedbackRepository.AtualizarAsync(feedback, cancellationToken);

        return FeedbackDto.De(feedback);
    }
}
