using KortexHub.Application.DTOs.Admin;
using KortexHub.Application.DTOs.Comunicacao;
using KortexHub.Application.UseCases.Admin;
using KortexHub.Application.UseCases.Comunicacao;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KortexHub.Api.Controllers;

/// <summary>
/// Área de Administração (RN41). O [Authorize(Roles)] responde 403 para perfil COMUM;
/// cada use case confere de novo no banco se a conta ainda é ADM ativo (INC4).
/// </summary>
[Authorize(Roles = PerfilAdmin)]
[Route("api/[controller]")]
public class AdminController : ApiControllerBase
{
    private readonly ListarFeedbacksUseCase _listarFeedbacksUseCase;
    private readonly ResponderFeedbackUseCase _responderFeedbackUseCase;
    private readonly CriarNotificacaoUseCase _criarNotificacaoUseCase;
    private readonly EncerrarNotificacaoUseCase _encerrarNotificacaoUseCase;
    private readonly ListarAdministradoresUseCase _listarAdministradoresUseCase;
    private readonly PromoverAdminUseCase _promoverAdminUseCase;
    private readonly RemoverAdminUseCase _removerAdminUseCase;

    public AdminController(
        ListarFeedbacksUseCase listarFeedbacksUseCase,
        ResponderFeedbackUseCase responderFeedbackUseCase,
        CriarNotificacaoUseCase criarNotificacaoUseCase,
        EncerrarNotificacaoUseCase encerrarNotificacaoUseCase,
        ListarAdministradoresUseCase listarAdministradoresUseCase,
        PromoverAdminUseCase promoverAdminUseCase,
        RemoverAdminUseCase removerAdminUseCase)
    {
        _listarFeedbacksUseCase = listarFeedbacksUseCase;
        _responderFeedbackUseCase = responderFeedbackUseCase;
        _criarNotificacaoUseCase = criarNotificacaoUseCase;
        _encerrarNotificacaoUseCase = encerrarNotificacaoUseCase;
        _listarAdministradoresUseCase = listarAdministradoresUseCase;
        _promoverAdminUseCase = promoverAdminUseCase;
        _removerAdminUseCase = removerAdminUseCase;
    }

    /// <param name="status">pendentes (padrão), respondidos ou todos.</param>
    [HttpGet("feedbacks")]
    [ProducesResponseType<IReadOnlyList<FeedbackDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarFeedbacks(
        [FromQuery] string? status,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanho = 20,
        CancellationToken cancellationToken = default)
    {
        return Ok(await _listarFeedbacksUseCase.ExecutarAsync(UsuarioId, status, pagina, tamanho, cancellationToken));
    }

    [HttpPost("feedbacks/{id:guid}/resposta")]
    [ProducesResponseType<FeedbackDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ResponderFeedback(
        [FromRoute] Guid id,
        [FromBody] ResponderFeedbackRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _responderFeedbackUseCase.ExecutarAsync(UsuarioId, id, request, cancellationToken));
    }

    [HttpPost("notificacoes")]
    [ProducesResponseType<NotificacaoSistemaDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> CriarNotificacao(
        [FromBody] CriarNotificacaoRequest request,
        CancellationToken cancellationToken)
    {
        var notificacao = await _criarNotificacaoUseCase.ExecutarAsync(UsuarioId, request, cancellationToken);
        return StatusCode(StatusCodes.Status201Created, notificacao);
    }

    [HttpPost("notificacoes/{id:guid}/encerrar")]
    [ProducesResponseType<NotificacaoSistemaDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> EncerrarNotificacao(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        return Ok(await _encerrarNotificacaoUseCase.ExecutarAsync(UsuarioId, id, cancellationToken));
    }

    [HttpGet("administradores")]
    [ProducesResponseType<IReadOnlyList<AdministradorDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListarAdministradores(CancellationToken cancellationToken)
    {
        return Ok(await _listarAdministradoresUseCase.ExecutarAsync(UsuarioId, cancellationToken));
    }

    /// <summary>Promove uma conta existente, pelo e-mail. O novo perfil vale na próxima renovação do token.</summary>
    [HttpPost("administradores")]
    [ProducesResponseType<AdministradorDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> PromoverAdministrador(
        [FromBody] PromoverAdminRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _promoverAdminUseCase.ExecutarAsync(UsuarioId, request, cancellationToken));
    }

    /// <summary>A conta volta a ser COMUM. O último ADM ativo não pode perder o acesso.</summary>
    [HttpDelete("administradores/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoverAdministrador(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        await _removerAdminUseCase.ExecutarAsync(UsuarioId, id, cancellationToken);
        return NoContent();
    }
}
