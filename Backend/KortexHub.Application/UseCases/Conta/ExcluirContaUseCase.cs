using KortexHub.Application.DTOs.Conta;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Conta;

public class ExcluirContaUseCase
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ICodigoVerificacaoRepository _codigoVerificacaoRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public ExcluirContaUseCase(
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
        ExcluirContaRequest request,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.ObterPorIdAsync(request.UsuarioId, cancellationToken)
            ?? throw new KeyNotFoundException("Usuário não encontrado.");

        if (!_passwordHasher.Verificar(request.SenhaAtual, usuario.SenhaHash))
        {
            throw new UnauthorizedAccessException("Senha atual inválida.");
        }

        var codigoValido = await _codigoVerificacaoRepository.ObterValidoAsync(
            usuario.Id,
            "EXCLUIR_CONTA",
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

        await _usuarioRepository.RemoverAsync(usuario, cancellationToken);
    }
}