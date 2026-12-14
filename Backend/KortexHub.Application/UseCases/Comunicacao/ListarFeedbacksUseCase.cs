using KortexHub.Application.DTOs.Comunicacao;
using KortexHub.Application.Services;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Comunicacao;

/// <summary>UC14: o ADM lista os feedbacks para responder, filtrando por pendentes, respondidos ou todos.</summary>
public class ListarFeedbacksUseCase
{
    public const int TamanhoPaginaMaximo = 100;

    private readonly IFeedbackRepository _feedbackRepository;
    private readonly VerificadorAdmin _verificadorAdmin;

    public ListarFeedbacksUseCase(IFeedbackRepository feedbackRepository, VerificadorAdmin verificadorAdmin)
    {
        _feedbackRepository = feedbackRepository;
        _verificadorAdmin = verificadorAdmin;
    }

    /// <param name="status">pendentes (padrão), respondidos ou todos.</param>
    public async Task<IReadOnlyList<FeedbackDto>> ExecutarAsync(
        Guid adminId,
        string? status,
        int pagina,
        int tamanhoPagina,
        CancellationToken cancellationToken = default)
    {
        await _verificadorAdmin.ObterAdminAtivoAsync(adminId, cancellationToken);

        bool? respondidos = (status?.Trim().ToLowerInvariant() ?? "pendentes") switch
        {
            "pendentes" => false,
            "respondidos" => true,
            "todos" => null,
            _ => throw new ValidacaoException("Status inválido. Use pendentes, respondidos ou todos.")
        };

        if (pagina < 1 || tamanhoPagina < 1 || tamanhoPagina > TamanhoPaginaMaximo)
        {
            throw new ValidacaoException($"Página deve ser a partir de 1 e o tamanho, de 1 a {TamanhoPaginaMaximo}.");
        }

        var feedbacks = await _feedbackRepository.ListarAsync(respondidos, pagina, tamanhoPagina, cancellationToken);
        return feedbacks.Select(FeedbackDto.De).ToList();
    }
}
