using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Application.Services;
using KortexHub.Domain.Exceptions;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Auth;

public class LoginUseCase
{
    /// <summary>RN35: a mesma mensagem para e-mail inexistente, senha errada, conta bloqueada.</summary>
    public const string MensagemFalha = "E-mail ou senha incorretos.";

    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly EmissorSessao _emissorSessao;
    private readonly TimeProvider _relogio;

    public LoginUseCase(
        IUsuarioRepository usuarioRepository,
        IPasswordHasher passwordHasher,
        EmissorSessao emissorSessao,
        TimeProvider relogio)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
        _emissorSessao = emissorSessao;
        _relogio = relogio;
    }

    public async Task<AuthResponse> ExecutarAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var agoraUtc = _relogio.GetUtcNow().UtcDateTime;
        var usuario = await _usuarioRepository.ObterPorEmailAsync(request.Email, cancellationToken);

        if (usuario is null)
        {
            // Gasta o mesmo tempo de uma conta real para não revelar se o e-mail existe.
            _passwordHasher.SimularVerificacao(request.Senha);
            throw new NaoAutorizadoException(MensagemFalha);
        }

        if (usuario.EstaBloqueado(agoraUtc))
        {
            throw new NaoAutorizadoException(MensagemFalha);
        }

        if (!_passwordHasher.Verificar(request.Senha, usuario.SenhaHash))
        {
            usuario.RegistrarFalhaLogin(agoraUtc);
            await _usuarioRepository.AtualizarAsync(usuario, cancellationToken);
            throw new NaoAutorizadoException(MensagemFalha);
        }

        // Zera as falhas e reativa a conta se ela estava desativada (RN34).
        var precisaGravar = usuario.RegistrarLoginBemSucedido(agoraUtc);

        // Hash antigo (menos iterações): refaz agora que temos a senha em mãos.
        if (_passwordHasher.PrecisaRehash(usuario.SenhaHash))
        {
            usuario.DefinirSenha(_passwordHasher.GerarHash(request.Senha), agoraUtc);
            precisaGravar = true;
        }

        if (precisaGravar)
        {
            await _usuarioRepository.AtualizarAsync(usuario, cancellationToken);
        }

        var sessao = await _emissorSessao.EmitirAsync(usuario, request.Dispositivo, cancellationToken);
        return sessao.Resposta;
    }
}
