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

    public ComunicacaoController(
        CriarFeedbackUseCase criarFeedbackUseCase,
        ListarNotificacoesAtivasUseCase listarNotificacoesAtivasUseCase)
    {
        _criarFeedbackUseCase = criarFeedbackUseCase;
        _listarNotificacoesAtivasUseCase = listarNotificacoesAtivasUseCase;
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

    private Guid? ObterUsuarioIdAutenticado()
    {
        var valorClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        return Guid.TryParse(valorClaim, out var id) ? id : null;
    }
}