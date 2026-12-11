using System.Security.Claims;
using KortexHub.Application.DTOs.Comunicacao;
using KortexHub.Application.UseCases.Comunicacao;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KortexHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ComunicacaoController : ControllerBase
{
    private readonly CriarFeedbackUseCase _criarFeedbackUseCase;
    private readonly ListarNotificacoesAtivasUseCase _listarNotificacoesAtivasUseCase;
    private readonly CriarNotificacaoUseCase _criarNotificacaoUseCase;
    private readonly ResponderFeedbackUseCase _responderFeedbackUseCase;

    public ComunicacaoController(
        CriarFeedbackUseCase criarFeedbackUseCase,
        ListarNotificacoesAtivasUseCase listarNotificacoesAtivasUseCase,
        CriarNotificacaoUseCase criarNotificacaoUseCase,
        ResponderFeedbackUseCase responderFeedbackUseCase)
    {
        _criarFeedbackUseCase = criarFeedbackUseCase;
        _listarNotificacoesAtivasUseCase = listarNotificacoesAtivasUseCase;
        _criarNotificacaoUseCase = criarNotificacaoUseCase;
        _responderFeedbackUseCase = responderFeedbackUseCase;
    }

    [Authorize]
    [HttpGet("notificacoes")]
    public async Task<IActionResult> ListarNotificacoes(CancellationToken cancellationToken)
    {
        var notificacoes = await _listarNotificacoesAtivasUseCase.ExecutarAsync(cancellationToken);
        return Ok(notificacoes);
    }

    [Authorize]
    [HttpPost("feedbacks")]
    public async Task<IActionResult> CriarFeedback(
        [FromBody] CriarFeedbackRequest request,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var feedback = await _criarFeedbackUseCase.ExecutarAsync(usuarioId.Value, request, cancellationToken);
        return CreatedAtAction(nameof(CriarFeedback), new { id = feedback.Id }, feedback);
    }

    [Authorize(Roles = "ADMIN")]
    [HttpPost("notificacoes")]
    public async Task<IActionResult> CriarNotificacao(
        [FromBody] CriarNotificacaoRequest request,
        CancellationToken cancellationToken)
    {
        var adminId = ObterUsuarioIdAutenticado();
        if (adminId is null) return Unauthorized();

        var notificacao = await _criarNotificacaoUseCase.ExecutarAsync(adminId.Value, request, cancellationToken);
        return CreatedAtAction(nameof(ListarNotificacoes), new { id = notificacao.Id }, notificacao);
    }

    [Authorize(Roles = "ADMIN")]
    [HttpPost("feedbacks/{id:guid}/responder")]
    public async Task<IActionResult> ResponderFeedback(
        [FromRoute] Guid id,
        [FromBody] ResponderFeedbackRequest request,
        CancellationToken cancellationToken)
    {
        var adminId = ObterUsuarioIdAutenticado();
        if (adminId is null) return Unauthorized();

        await _responderFeedbackUseCase.ExecutarAsync(adminId.Value, id, request, cancellationToken);
        return NoContent();
    }

    private Guid? ObterUsuarioIdAutenticado()
    {
        var valorClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        return Guid.TryParse(valorClaim, out var id) ? id : null;
    }
}