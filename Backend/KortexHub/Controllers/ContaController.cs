using KortexHub.Application.DTOs.Conta;
using KortexHub.Application.UseCases.Conta;
using Microsoft.AspNetCore.Mvc;

namespace KortexHub.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContaController : ControllerBase
{
    private readonly SolicitarCodigoVerificacaoUseCase _solicitarCodigoUseCase;
    private readonly AlterarSenhaUseCase _alterarSenhaUseCase;
    private readonly AlterarEmailUseCase _alterarEmailUseCase;

    public ContaController(
        SolicitarCodigoVerificacaoUseCase solicitarCodigoUseCase,
        AlterarSenhaUseCase alterarSenhaUseCase,
        AlterarEmailUseCase alterarEmailUseCase)
    {
        _solicitarCodigoUseCase = solicitarCodigoUseCase;
        _alterarSenhaUseCase = alterarSenhaUseCase;
        _alterarEmailUseCase = alterarEmailUseCase;
    }

    [HttpPost("solicitar-codigo")]
    public async Task<IActionResult> SolicitarCodigo(
        [FromBody] SolicitarCodigoRequest request,
        CancellationToken cancellationToken)
    {
        await _solicitarCodigoUseCase.ExecutarAsync(request, cancellationToken);
        return Ok(new { mensagem = "Se o e-mail existir, o código de verificação foi enviado." });
    }

    [HttpPost("alterar-senha")]
    public async Task<IActionResult> AlterarSenha(
        [FromBody] AlterarSenhaRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await _alterarSenhaUseCase.ExecutarAsync(request, cancellationToken);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPost("alterar-email")]
    public async Task<IActionResult> AlterarEmail(
        [FromBody] AlterarEmailRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await _alterarEmailUseCase.ExecutarAsync(request, cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { mensagem = ex.Message });
        }
        catch (UnauthorizedAccessException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }
}