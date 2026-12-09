using System.Security.Claims;
using KortexHub.Application.DTOs.Backup;
using KortexHub.Application.UseCases.Backup;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KortexHub.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class BackupController : ControllerBase
{
    private readonly ObterBackupMetadadosUseCase _obterBackupMetadadosUseCase;
    private readonly RegistrarBackupMetadadosUseCase _registrarBackupMetadadosUseCase;

    public BackupController(
        ObterBackupMetadadosUseCase obterBackupMetadadosUseCase,
        RegistrarBackupMetadadosUseCase registrarBackupMetadadosUseCase)
    {
        _obterBackupMetadadosUseCase = obterBackupMetadadosUseCase;
        _registrarBackupMetadadosUseCase = registrarBackupMetadadosUseCase;
    }

    [HttpGet("chave")]
    public async Task<IActionResult> ObterChave(CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var metadados = await _obterBackupMetadadosUseCase.ExecutarAsync(usuarioId.Value, cancellationToken);
        return metadados is null ? NotFound(new { mensagem = "Nenhuma chave de backup registrada." }) : Ok(metadados);
    }

    [HttpPut("chave")]
    public async Task<IActionResult> SalvarChave(
        [FromBody] AtualizarBackupMetadadosRequest request,
        CancellationToken cancellationToken)
    {
        var usuarioId = ObterUsuarioIdAutenticado();
        if (usuarioId is null) return Unauthorized();

        var metadados = await _registrarBackupMetadadosUseCase.ExecutarAsync(usuarioId.Value, request, cancellationToken);
        return Ok(metadados);
    }

    private Guid? ObterUsuarioIdAutenticado()
    {
        var valorClaim = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        return Guid.TryParse(valorClaim, out var id) ? id : null;
    }
}