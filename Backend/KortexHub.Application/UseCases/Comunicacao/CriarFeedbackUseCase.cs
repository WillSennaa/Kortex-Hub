using KortexHub.Application.DTOs.Comunicacao;
using KortexHub.Domain.Common;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Enums;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Comunicacao;

public class CriarFeedbackUseCase
{
    /// <summary>RN42: no máximo 5 feedbacks por hora por conta, para ninguém lotar a caixa dos ADMs.</summary>
    public const int MaxFeedbacksPorHora = 5;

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

        var agoraUtc = _relogio.GetUtcNow().UtcDateTime;
        var enviadosNaUltimaHora = await _feedbackRepository.ContarEnviadosDesdeAsync(usuarioId, agoraUtc.AddHours(-1), cancellationToken);
        if (enviadosNaUltimaHora >= MaxFeedbacksPorHora)
        {
            throw new LimiteExcedidoException("Você enviou muitos feedbacks. Tente novamente mais tarde.");
        }

        var feedback = Feedback.Criar(usuarioId, tipo, request.Mensagem, agoraUtc);
        await _feedbackRepository.AdicionarAsync(feedback, cancellationToken);

        return FeedbackDto.De(feedback);
    }
}
