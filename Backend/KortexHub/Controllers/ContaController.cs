using KortexHub.Api.Configuracao;
using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.DTOs.Conta;
using KortexHub.Application.UseCases.Conta;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace KortexHub.Api.Controllers;

/// <summary>
/// As rotas que enviam ou conferem códigos têm limite por IP (RN35). Consultar a conta e
/// alterar o nome não mexem em credenciais e ficam fora desse limite.
/// </summary>
[Route("api/[controller]")]
[EnableRateLimiting(LimitesRequisicao.Autenticacao)]
public class ContaController : ApiControllerBase
{
    private readonly ObterContaUseCase _obterContaUseCase;
    private readonly AlterarNomeUseCase _alterarNomeUseCase;
    private readonly SolicitarCodigoVerificacaoUseCase _solicitarCodigoUseCase;
    private readonly ConfirmarEmailUseCase _confirmarEmailUseCase;
    private readonly AlterarSenhaUseCase _alterarSenhaUseCase;
    private readonly AlterarEmailUseCase _alterarEmailUseCase;
    private readonly RecuperarSenhaUseCase _recuperarSenhaUseCase;
    private readonly DesativarContaUseCase _desativarContaUseCase;
    private readonly ExcluirContaUseCase _excluirContaUseCase;

    public ContaController(
        ObterContaUseCase obterContaUseCase,
        AlterarNomeUseCase alterarNomeUseCase,
        SolicitarCodigoVerificacaoUseCase solicitarCodigoUseCase,
        ConfirmarEmailUseCase confirmarEmailUseCase,
        AlterarSenhaUseCase alterarSenhaUseCase,
        AlterarEmailUseCase alterarEmailUseCase,
        RecuperarSenhaUseCase recuperarSenhaUseCase,
        DesativarContaUseCase desativarContaUseCase,
        ExcluirContaUseCase excluirContaUseCase)
    {
        _obterContaUseCase = obterContaUseCase;
        _alterarNomeUseCase = alterarNomeUseCase;
        _solicitarCodigoUseCase = solicitarCodigoUseCase;
        _confirmarEmailUseCase = confirmarEmailUseCase;
        _alterarSenhaUseCase = alterarSenhaUseCase;
        _alterarEmailUseCase = alterarEmailUseCase;
        _recuperarSenhaUseCase = recuperarSenhaUseCase;
        _desativarContaUseCase = desativarContaUseCase;
        _excluirContaUseCase = excluirContaUseCase;
    }

    /// <summary>Dados da conta logada (RF01, UC04).</summary>
    [Authorize]
    [DisableRateLimiting]
    [HttpGet]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Obter(CancellationToken cancellationToken)
    {
        return Ok(await _obterContaUseCase.ExecutarAsync(UsuarioId, cancellationToken));
    }

    /// <summary>Altera nome e sobrenome (RF01, UC04).</summary>
    [Authorize]
    [DisableRateLimiting]
    [HttpPut("nome")]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> AlterarNome(
        [FromBody] AlterarNomeRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _alterarNomeUseCase.ExecutarAsync(UsuarioId, request, cancellationToken));
    }

    /// <summary>Código para CONFIRMAR_EMAIL, TROCAR_EMAIL (vai para o e-mail novo), TROCAR_SENHA ou EXCLUIR_CONTA.</summary>
    [Authorize]
    [HttpPost("codigo")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> SolicitarCodigo(
        [FromBody] SolicitarCodigoRequest request,
        CancellationToken cancellationToken)
    {
        await _solicitarCodigoUseCase.SolicitarAsync(UsuarioId, request, cancellationToken);
        return Accepted(new { mensagem = "Código de verificação enviado." });
    }

    [AllowAnonymous]
    [HttpPost("recuperar-senha/codigo")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> SolicitarCodigoRecuperacao(
        [FromBody] SolicitarRecuperacaoSenhaRequest request,
        CancellationToken cancellationToken)
    {
        await _solicitarCodigoUseCase.SolicitarRecuperacaoSenhaAsync(request, cancellationToken);
        return Accepted(new { mensagem = "Se o e-mail estiver cadastrado, enviaremos um código." });
    }

    [AllowAnonymous]
    [HttpPost("recuperar-senha")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RecuperarSenha(
        [FromBody] RecuperarSenhaRequest request,
        CancellationToken cancellationToken)
    {
        await _recuperarSenhaUseCase.ExecutarAsync(request, cancellationToken);
        return NoContent();
    }

    [Authorize]
    [HttpPost("confirmar-email")]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ConfirmarEmail(
        [FromBody] ConfirmarEmailRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _confirmarEmailUseCase.ExecutarAsync(UsuarioId, request, cancellationToken));
    }

    /// <summary>Troca a senha, encerra as outras sessões e devolve uma sessão nova para este aparelho.</summary>
    [Authorize]
    [HttpPost("alterar-senha")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    public async Task<IActionResult> AlterarSenha(
        [FromBody] AlterarSenhaRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _alterarSenhaUseCase.ExecutarAsync(UsuarioId, request, cancellationToken));
    }

    [Authorize]
    [HttpPost("alterar-email")]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> AlterarEmail(
        [FromBody] AlterarEmailRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await _alterarEmailUseCase.ExecutarAsync(UsuarioId, request, cancellationToken));
    }

    /// <summary>Desativação reversível: entrar de novo com e-mail e senha reativa a conta.</summary>
    [Authorize]
    [HttpPost("desativar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Desativar(
        [FromBody] DesativarContaRequest request,
        CancellationToken cancellationToken)
    {
        await _desativarContaUseCase.ExecutarAsync(UsuarioId, request, cancellationToken);
        return NoContent();
    }

    /// <summary>Exclusão definitiva (RN34). POST porque leva corpo; DELETE com corpo é mal suportado por proxies e clientes HTTP.</summary>
    [Authorize]
    [HttpPost("excluir")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Excluir(
        [FromBody] ExcluirContaRequest request,
        CancellationToken cancellationToken)
    {
        await _excluirContaUseCase.ExecutarAsync(UsuarioId, request, cancellationToken);
        return NoContent();
    }
}
