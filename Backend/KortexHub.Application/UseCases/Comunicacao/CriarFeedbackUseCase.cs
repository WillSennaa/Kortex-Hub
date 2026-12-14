using KortexHub.Application.DTOs.Comunicacao;
using KortexHub.Domain.Common;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Enums;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Comunicacao;

public class CriarFeedbackUseCase
{
    private readonly IFeedbackRepository _feedbackRepository;
    private readonly TimeProvider _relogio;

    public CriarFeedbackUseCase(IFeedbackRepository feedbackRepository, TimeProvider relogio)
    {
        _feedbackRepository = feedbackRepository;
        _relogio = relogio;
    }

    public async Task<FeedbackDto> ExecutarAsync(
        Guid usuarioId,
        CriarFeedbackRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!CodigoEnum.TentarConverter<TipoFeedback>(request.Tipo, out var tipo))
        {
            throw new ValidacaoException($"Tipo de feedback inválido. Use {CodigoEnum.CodigosAceitos<TipoFeedback>()}.");
        }

        var feedback = Feedback.Criar(usuarioId, tipo, request.Mensagem, _relogio.GetUtcNow().UtcDateTime);
        await _feedbackRepository.AdicionarAsync(feedback, cancellationToken);

        return FeedbackDto.De(feedback);
    }
}
