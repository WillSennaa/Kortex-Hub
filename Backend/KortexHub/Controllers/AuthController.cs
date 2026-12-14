using KortexHub.Api.Configuracao;
using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.UseCases.Auth;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace KortexHub.Api.Controllers;

[Route("api/[controller]")]
public class AuthController : ApiControllerBase
{
    private readonly RegistrarUsuarioUseCase _registrarUsuarioUseCase;
    private readonly LoginUseCase _loginUseCase;
    private readonly RefreshTokenUseCase _refreshTokenUseCase;
    private readonly LogoutUseCase _logoutUseCase;

    public AuthController(
        RegistrarUsuarioUseCase registrarUsuarioUseCase,
        LoginUseCase loginUseCase,
        RefreshTokenUseCase refreshTokenUseCase,
        LogoutUseCase logoutUseCase)
    {
        _registrarUsuarioUseCase = registrarUsuarioUseCase;
        _loginUseCase = loginUseCase;
        _refreshTokenUseCase = refreshTokenUseCase;
        _logoutUseCase = logoutUseCase;
    }

    [HttpPost("registrar")]
    [EnableRateLimiting(LimitesRequisicao.Autenticacao)]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> Registrar(
        [FromBody] RegistrarUsuarioRequest request,
        CancellationToken cancellationToken)
    {
        // RN35: mesma resposta para e-mail novo e já cadastrado. Em seguida, o app faz o login.
        await _registrarUsuarioUseCase.ExecutarAsync(request, cancellationToken);
        return Accepted(new { mensagem = RegistrarUsuarioUseCase.MensagemCadastro });
    }

    [HttpPost("login")]
    [EnableRateLimiting(LimitesRequisicao.Autenticacao)]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _loginUseCase.ExecutarAsync(request, cancellationToken));
    }

    [HttpPost("refresh")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Refresh(
        [FromBody] RefreshTokenRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _refreshTokenUseCase.ExecutarAsync(request, cancellationToken));
    }

    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(
        [FromBody] LogoutRequest request,
        CancellationToken cancellationToken)
    {
        await _logoutUseCase.ExecutarAsync(request, cancellationToken);
        return NoContent();
    }
}
