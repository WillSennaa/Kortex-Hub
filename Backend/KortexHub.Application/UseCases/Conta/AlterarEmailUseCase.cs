using KortexHub.Application.DTOs.Conta;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Conta;

public class AlterarEmailUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ICodigoVerificacaoRepository _codigoVerificacaoRepository;
    private readonly IJwtTokenService _jwtTokenService;

    public AlterarEmailUseCase(
        IUsuarioRepository usuarioRepository,
        ICodigoVerificacaoRepository codigoVerificacaoRepository,
        IJwtTokenService jwtTokenService)
    {
        _usuarioRepository = usuarioRepository;
        _codigoVerificacaoRepository = codigoVerificacaoRepository;
        _jwtTokenService = jwtTokenService;
    }

    public async Task ExecutarAsync(
        AlterarEmailRequest request,
        CancellationToken cancellationToken = default)
    {
        var novoEmailNormalizado = request.NovoEmail.Trim().ToLowerInvariant();

        if (await _usuarioRepository.ExisteEmailAsync(novoEmailNormalizado, cancellationToken))
        {
            throw new InvalidOperationException("Este e-mail já está em uso por outra conta.");
        }

        var usuario = await _usuarioRepository.ObterPorIdAsync(request.UsuarioId, cancellationToken)
            ?? throw new KeyNotFoundException("Usuário não encontrado.");

        var codigoValido = await _codigoVerificacaoRepository.ObterValidoAsync(
            usuario.Id,
            "TROCAR_EMAIL",
            cancellationToken);

        var agoraUtc = DateTime.UtcNow;
        if (codigoValido is null
            || codigoValido.UsadoEm is not null
            || codigoValido.ExpiraEm <= agoraUtc
            || codigoValido.Tentativas >= 5
            || !string.Equals(codigoValido.NovoEmail, novoEmailNormalizado, StringComparison.OrdinalIgnoreCase))
        {
            throw new UnauthorizedAccessException("Código de verificação inválido ou expirado.");
        }

        var codigoHashInformado = _jwtTokenService.CalcularHashToken(request.Codigo.Trim());
        if (codigoValido.CodigoHash != codigoHashInformado)
        {
            codigoValido.Tentativas++;
            await _codigoVerificacaoRepository.AtualizarAsync(codigoValido, cancellationToken);
            throw new UnauthorizedAccessException("Código de verificação inválido ou expirado.");
        }

        usuario.Email = novoEmailNormalizado;
        usuario.EmailVerificadoEm = agoraUtc;
        usuario.AtualizadoEm = agoraUtc;
        await _usuarioRepository.AtualizarAsync(usuario, cancellationToken);

        codigoValido.UsadoEm = agoraUtc;
        await _codigoVerificacaoRepository.AtualizarAsync(codigoValido, cancellationToken);
    }
}