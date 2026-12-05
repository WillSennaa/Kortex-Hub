using System.Security.Cryptography;
using KortexHub.Application.DTOs.Conta;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Conta;

public class SolicitarCodigoVerificacaoUseCase
{
    private static readonly HashSet<string> FinalidadesValidas =
    [
        "CONFIRMAR_EMAIL",
        "TROCAR_EMAIL",
        "TROCAR_SENHA",
        "RECUPERAR_SENHA",
        "EXCLUIR_CONTA"
    ];

    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ICodigoVerificacaoRepository _codigoVerificacaoRepository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IEmailSender _emailSender;

    public SolicitarCodigoVerificacaoUseCase(
        IUsuarioRepository usuarioRepository,
        ICodigoVerificacaoRepository codigoVerificacaoRepository,
        IJwtTokenService jwtTokenService,
        IEmailSender emailSender)
    {
        _usuarioRepository = usuarioRepository;
        _codigoVerificacaoRepository = codigoVerificacaoRepository;
        _jwtTokenService = jwtTokenService;
        _emailSender = emailSender;
    }

    public async Task ExecutarAsync(
        SolicitarCodigoRequest request,
        CancellationToken cancellationToken = default)
    {
        var finalidade = request.Finalidade.Trim().ToUpperInvariant();
        if (!FinalidadesValidas.Contains(finalidade))
        {
            throw new ArgumentException("Finalidade de código inválida.");
        }

        var novoEmailNormalizado = string.IsNullOrWhiteSpace(request.NovoEmail)
            ? null
            : request.NovoEmail.Trim().ToLowerInvariant();

        if (finalidade == "TROCAR_EMAIL" && novoEmailNormalizado is null)
        {
            throw new ArgumentException("NovoEmail é obrigatório para a finalidade TROCAR_EMAIL.");
        }

        if (finalidade != "TROCAR_EMAIL" && novoEmailNormalizado is not null)
        {
            throw new ArgumentException("NovoEmail só pode ser informado quando a finalidade for TROCAR_EMAIL.");
        }

        var usuario = await _usuarioRepository.ObterPorEmailAsync(request.Email, cancellationToken);
        if (usuario is null)
        {
            return;
        }

        var codigoPuro = RandomNumberGenerator.GetInt32(100000, 1000000).ToString("D6");
        var codigoHash = _jwtTokenService.CalcularHashToken(codigoPuro);
        var agoraUtc = DateTime.UtcNow;

        var codigoEntity = new CodigoVerificacao
        {
            Id = Guid.NewGuid(),
            UsuarioId = usuario.Id,
            Finalidade = finalidade,
            CodigoHash = codigoHash,
            NovoEmail = novoEmailNormalizado,
            Tentativas = 0,
            CriadoEm = agoraUtc,
            ExpiraEm = agoraUtc.AddMinutes(15),
            UsadoEm = null
        };

        await _codigoVerificacaoRepository.AdicionarAsync(codigoEntity, cancellationToken);
        await _emailSender.EnviarCodigoVerificacaoAsync(
            usuario.Email,
            codigoPuro,
            finalidade,
            cancellationToken);
    }
}