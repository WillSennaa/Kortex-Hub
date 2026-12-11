using System.Security.Claims;
using KortexHub.Application.DTOs.Conta;
using KortexHub.Application.UseCases.Conta;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KortexHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContaController : ControllerBase
{
    private readonly SolicitarCodigoVerificacaoUseCase _solicitarCodigoUseCase;
    private readonly AlterarSenhaUseCase _alterarSenhaUseCase;
    private readonly AlterarEmailUseCase _alterarEmailUseCase;
    private readonly RecuperarSenhaUseCase _recuperarSenhaUseCase;
    private readonly ExcluirContaUseCase _excluirContaUseCase;

    public ContaController(
        SolicitarCodigoVerificacaoUseCase solicitarCodigoUseCase,
        AlterarSenhaUseCase alterarSenhaUseCase,
        AlterarEmailUseCase alterarEmailUseCase,
        RecuperarSenhaUseCase recuperarSenhaUseCase,
        ExcluirContaUseCase excluirContaUseCase)
    {
        _solicitarCodigoUseCase = solicitarCodigoUseCase;
        _alterarSenhaUseCase = alterarSenhaUseCase;
        _alterarEmailUseCase = alterarEmailUseCase;
        _recuperarSenhaUseCase = recuperarSenhaUseCase;
        _excluirContaUseCase = excluirContaUseCase;
    }

    [HttpPost("solicitar-codigo")]
    public async Task<IActionResult> SolicitarCodigo(
        [FromBody] SolicitarCodigoRequest request,
        CancellationToken cancellationToken)
    {
        await _solicitarCodigoUseCase.ExecutarAsync(request, cancellationToken);
        return Ok(new { mensagem = "Se o e-mail existir, o código de verificação foi enviado." });
    }

    [Authorize]
    [HttpPost("alterar-senha")]
    public async Task<IActionResult> AlterarSenha(
        [FromBody] AlterarSenhaRequest request,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var comando = request with { UsuarioId = usuarioId.Value };
        await _alterarSenhaUseCase.ExecutarAsync(comando, cancellationToken);
        return NoContent();
    }

    [Authorize]
    [HttpPost("alterar-email")]
    public async Task<IActionResult> AlterarEmail(
        [FromBody] AlterarEmailRequest request,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var comando = request with { UsuarioId = usuarioId.Value };
        await _alterarEmailUseCase.ExecutarAsync(comando, cancellationToken);
        return NoContent();
    }

    [HttpPost("recuperar-senha")]
    public async Task<IActionResult> RecuperarSenha(
        [FromBody] RecuperarSenhaRequest request,
        CancellationToken cancellationToken)
    {
        await _recuperarSenhaUseCase.ExecutarAsync(request, cancellationToken);
        return NoContent();
    }

    [Authorize]
    [HttpDelete("excluir-conta")]
    public async Task<IActionResult> ExcluirConta(
        [FromBody] ExcluirContaRequest request,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var comando = request with { UsuarioId = usuarioId.Value };
        await _excluirContaUseCase.ExecutarAsync(comando, cancellationToken);
        return NoContent();
    }

    private Guid? ObterUsuarioIdAutenticado()
    {
        var valorClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        return Guid.TryParse(valorClaim, out var id) ? id : null;
    }
}