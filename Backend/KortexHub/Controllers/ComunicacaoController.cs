using KortexHub.Application.DTOs.Comunicacao;
using KortexHub.Application.UseCases.Comunicacao;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KortexHub.Api.Controllers;

/// <summary>Avisos e feedbacks do lado do usuário. As ações de ADM ficam no AdminController.</summary>
[Authorize]
[Route("api/[controller]")]
public class ComunicacaoController : ApiControllerBase
{
    private readonly ListarNotificacoesAtivasUseCase _listarNotificacoesAtivasUseCase;
    private readonly CriarFeedbackUseCase _criarFeedbackUseCase;
    private readonly ListarMeusFeedbacksUseCase _listarMeusFeedbacksUseCase;

    public ComunicacaoController(
        ListarNotificacoesAtivasUseCase listarNotificacoesAtivasUseCase,
        CriarFeedbackUseCase criarFeedbackUseCase,
        ListarMeusFeedbacksUseCase listarMeusFeedbacksUseCase)
    {
        _listarNotificacoesAtivasUseCase = listarNotificacoesAtivasUseCase;
        _criarFeedbackUseCase = criarFeedbackUseCase;
        _listarMeusFeedbacksUseCase = listarMeusFeedbacksUseCase;
    }

    [HttpGet("notificacoes")]
    [ProducesResponseType<IReadOnlyList<NotificacaoSistemaDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarNotificacoes(CancellationToken cancellationToken)
    {
        return Ok(await _listarNotificacoesAtivasUseCase.ExecutarAsync(cancellationToken));
    }

    [HttpPost("feedbacks")]
    [ProducesResponseType<FeedbackDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> CriarFeedback(
        [FromBody] CriarFeedbackRequest request,
        CancellationToken cancellationToken)
    {
        var feedback = await _criarFeedbackUseCase.ExecutarAsync(UsuarioId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, feedback);
    }

    /// <summary>"Meus feedbacks": os envios do usuário, com as respostas dos ADMs.</summary>
    [HttpGet("feedbacks")]
    [ProducesResponseType<IReadOnlyList<FeedbackDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarMeusFeedbacks(CancellationToken cancellationToken)
    {
        return Ok(await _listarMeusFeedbacksUseCase.ExecutarAsync(UsuarioId, cancellationToken));
    }
}
