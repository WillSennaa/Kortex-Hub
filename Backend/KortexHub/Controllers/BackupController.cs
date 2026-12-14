using KortexHub.Application.DTOs.Backup;
using KortexHub.Application.UseCases.Backup;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KortexHub.Api.Controllers;

/// <summary>Custódia da chave do backup cifrado (ADR-11). O arquivo em si vai direto do app para o Google Drive.</summary>
[Authorize]
[Route("api/[controller]")]
public class BackupController : ApiControllerBase
{
    private readonly AtivarBackupUseCase _ativarBackupUseCase;
    private readonly ObterChaveBackupUseCase _obterChaveBackupUseCase;

    public BackupController(
        AtivarBackupUseCase ativarBackupUseCase,
        ObterChaveBackupUseCase obterChaveBackupUseCase)
    {
        _ativarBackupUseCase = ativarBackupUseCase;
        _obterChaveBackupUseCase = obterChaveBackupUseCase;
    }

    /// <summary>Ativa o backup: gera a chave na primeira vez; depois, devolve sempre a mesma.</summary>
    [HttpPost("chave")]
    [ProducesResponseType<ChaveBackupDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Ativar(CancellationToken cancellationToken)
    {
        return Ok(await _ativarBackupUseCase.ExecutarAsync(UsuarioId, cancellationToken));
    }

    /// <summary>Obtém a chave para restaurar o backup (ex.: em um aparelho novo). 404 se o backup nunca foi ativado.</summary>
    [HttpGet("chave")]
    [ProducesResponseType<ChaveBackupDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterChave(CancellationToken cancellationToken)
    {
        return Ok(await _obterChaveBackupUseCase.ExecutarAsync(UsuarioId, cancellationToken));
    }
}
