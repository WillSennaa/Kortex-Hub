using KortexHub.Application.DTOs.Conta;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Conta;

public class RecuperarSenhaUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ICodigoVerificacaoRepository _codigoVerificacaoRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public RecuperarSenhaUseCase(
        IUsuarioRepository usuarioRepository,
        ICodigoVerificacaoRepository codigoVerificacaoRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _usuarioRepository = usuarioRepository;
        _codigoVerificacaoRepository = codigoVerificacaoRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task ExecutarAsync(
        RecuperarSenhaRequest request,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.ObterPorEmailAsync(request.Email, cancellationToken);
        if (usuario is null || usuario.Status != "ATIVO")
        {
            throw new UnauthorizedAccessException("Código de verificação inválido ou expirado.");
        }

        var codigoValido = await _codigoVerificacaoRepository.ObterValidoAsync(
            usuario.Id,
            "RECUPERAR_SENHA",
            cancellationToken);

        var agoraUtc = DateTime.UtcNow;
        if (codigoValido is null || codigoValido.UsadoEm is not null || codigoValido.ExpiraEm <= agoraUtc || codigoValido.Tentativas >= 5)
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

        usuario.SenhaHash = _passwordHasher.GerarHash(request.NovaSenha);
        usuario.FalhasLogin = 0;
        usuario.BloqueadoAte = null;
        usuario.AtualizadoEm = agoraUtc;
        await _usuarioRepository.AtualizarAsync(usuario, cancellationToken);

        codigoValido.UsadoEm = agoraUtc;
        await _codigoVerificacaoRepository.AtualizarAsync(codigoValido, cancellationToken);
    }
}