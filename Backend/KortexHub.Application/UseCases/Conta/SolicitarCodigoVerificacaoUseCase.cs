using System.Security.Cryptography;
using KortexHub.Application.DTOs.Conta;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Common;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Enums;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Conta;

/// <summary>Emite códigos de verificação por e-mail (RN05).</summary>
public class SolicitarCodigoVerificacaoUseCase
{
    /// <summary>
    /// RN35: no máximo 5 códigos por hora, por conta e finalidade. Junto com as 5 tentativas
    /// por código, isso limita um ataque a 25 palpites por hora em 1 milhão de combinações.
    /// </summary>
    public const int MaxCodigosPorHora = 5;

    private static readonly TipoCodigoVerificacao[] FinalidadesUsuarioLogado =
    [
        TipoCodigoVerificacao.ConfirmarEmail,
        TipoCodigoVerificacao.TrocarEmail,
        TipoCodigoVerificacao.TrocarSenha,
        TipoCodigoVerificacao.ExcluirConta
    ];

    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ICodigoVerificacaoRepository _codigoRepository;
    private readonly ITokenHasher _tokenHasher;
    private readonly IEmailSender _emailSender;
    private readonly TimeProvider _relogio;

    public SolicitarCodigoVerificacaoUseCase(
        IUsuarioRepository usuarioRepository,
        ICodigoVerificacaoRepository codigoRepository,
        ITokenHasher tokenHasher,
        IEmailSender emailSender,
        TimeProvider relogio)
    {
        _usuarioRepository = usuarioRepository;
        _codigoRepository = codigoRepository;
        _tokenHasher = tokenHasher;
        _emailSender = emailSender;
        _relogio = relogio;
    }

    /// <summary>Código para um usuário logado. Em TROCAR_EMAIL, o código vai para o e-mail novo.</summary>
    public async Task SolicitarAsync(
        Guid usuarioId,
        SolicitarCodigoRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!CodigoEnum.TentarConverter<TipoCodigoVerificacao>(request.Finalidade, out var finalidade)
            || !FinalidadesUsuarioLogado.Contains(finalidade))
        {
            throw new ValidacaoException(
                "Finalidade inválida. Use CONFIRMAR_EMAIL, TROCAR_EMAIL, TROCAR_SENHA ou EXCLUIR_CONTA.");
        }

        var usuario = await _usuarioRepository.ObterPorIdAsync(usuarioId, cancellationToken)
            ?? throw new NaoAutorizadoException("Sessão inválida.");

        string? novoEmail = null;
        var destino = usuario.Email;

        switch (finalidade)
        {
            case TipoCodigoVerificacao.TrocarEmail:
                if (string.IsNullOrWhiteSpace(request.NovoEmail))
                {
                    throw new ValidacaoException("Informe o novo e-mail para a finalidade TROCAR_EMAIL.");
                }

                novoEmail = Usuario.NormalizarEmail(request.NovoEmail);
                if (novoEmail == usuario.Email)
                {
                    throw new ValidacaoException("O novo e-mail é igual ao atual.");
                }

                if (await _usuarioRepository.ExisteEmailAsync(novoEmail, cancellationToken))
                {
                    throw new ConflitoException("Este e-mail já está em uso por outra conta.");
                }

                destino = novoEmail; // RN05: confirmar que a pessoa controla o endereço novo.
                break;

            case TipoCodigoVerificacao.ConfirmarEmail when usuario.EmailVerificado:
                throw new ConflitoException("O e-mail já está confirmado.");

            default:
                if (!string.IsNullOrWhiteSpace(request.NovoEmail))
                {
                    throw new ValidacaoException("NovoEmail só pode ser informado na finalidade TROCAR_EMAIL.");
                }

                break;
        }

        if (await LimiteAtingidoAsync(usuario.Id, finalidade, cancellationToken))
        {
            throw new LimiteExcedidoException("Você pediu muitos códigos. Tente novamente mais tarde.");
        }

        await EmitirAsync(usuario.Id, finalidade, novoEmail, destino, cancellationToken);
    }

    /// <summary>
    /// Código anônimo para recuperar a senha. Nunca revela se o e-mail existe nem se o
    /// limite foi atingido: nesses casos simplesmente não envia nada (RN35).
    /// </summary>
    public async Task SolicitarRecuperacaoSenhaAsync(
        SolicitarRecuperacaoSenhaRequest request,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _usuarioRepository.ObterPorEmailAsync(request.Email, cancellationToken);
        if (usuario is null)
        {
            return;
        }

        if (await LimiteAtingidoAsync(usuario.Id, TipoCodigoVerificacao.RecuperarSenha, cancellationToken))
        {
            return;
        }

        await EmitirAsync(usuario.Id, TipoCodigoVerificacao.RecuperarSenha, null, usuario.Email, cancellationToken);
    }

    private async Task<bool> LimiteAtingidoAsync(
        Guid usuarioId,
        TipoCodigoVerificacao finalidade,
        CancellationToken cancellationToken)
    {
        var umaHoraAtras = _relogio.GetUtcNow().UtcDateTime.AddHours(-1);
        var emitidos = await _codigoRepository.ContarEmitidosDesdeAsync(usuarioId, finalidade, umaHoraAtras, cancellationToken);
        return emitidos >= MaxCodigosPorHora;
    }

    private async Task EmitirAsync(
        Guid usuarioId,
        TipoCodigoVerificacao finalidade,
        string? novoEmail,
        string destino,
        CancellationToken cancellationToken)
    {
        var agoraUtc = _relogio.GetUtcNow().UtcDateTime;

        // Só o código mais novo vale.
        await _codigoRepository.InvalidarPendentesAsync(usuarioId, finalidade, agoraUtc, cancellationToken);

        var codigoPuro = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
        var codigo = CodigoVerificacao.Criar(usuarioId, finalidade, _tokenHasher.HashCodigo(codigoPuro), novoEmail, agoraUtc);

        await _codigoRepository.AdicionarAsync(codigo, cancellationToken);
        await _emailSender.EnviarCodigoVerificacaoAsync(destino, codigoPuro, finalidade, cancellationToken);
    }
}
