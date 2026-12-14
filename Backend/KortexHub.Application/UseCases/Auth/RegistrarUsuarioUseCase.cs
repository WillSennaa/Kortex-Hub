using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Interfaces.Repositories;

namespace KortexHub.Application.UseCases.Auth;

public class RegistrarUsuarioUseCase
{
    /// <summary>RN35: a mesma resposta para e-mail novo e e-mail já cadastrado.</summary>
    public const string MensagemCadastro = "Cadastro recebido. Entre com seu e-mail e senha para continuar.";

    private readonly IUsuarioRepository _usuarioRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEmailSender _emailSender;
    private readonly TimeProvider _relogio;

    public RegistrarUsuarioUseCase(
        IUsuarioRepository usuarioRepository,
        IPasswordHasher passwordHasher,
        IEmailSender emailSender,
        TimeProvider relogio)
    {
        _usuarioRepository = usuarioRepository;
        _passwordHasher = passwordHasher;
        _emailSender = emailSender;
        _relogio = relogio;
    }

    /// <summary>
    /// RN35: o cadastro nunca revela se o e-mail já existe. Os dois casos geram o hash da senha
    /// e tentam gravar (mesmo tempo de resposta) e recebem a mesma resposta. Se o e-mail já existia,
    /// a conta antiga não muda e o dono do e-mail recebe um aviso. Depois do cadastro, o app faz
    /// login com o e-mail e a senha informados; se a conta já existia com outra senha, o login
    /// falha com a mensagem neutra de sempre.
    /// </summary>
    public async Task ExecutarAsync(
        RegistrarUsuarioRequest request,
        CancellationToken cancellationToken = default)
    {
        var usuario = Usuario.Criar(
            request.Nome,
            request.Sobrenome,
            request.Email,
            _passwordHasher.GerarHash(request.Senha),
            _relogio.GetUtcNow().UtcDateTime);

        // RN01: o índice único do banco decide, inclusive com dois cadastros iguais ao mesmo tempo.
        if (!await _usuarioRepository.AdicionarSeEmailLivreAsync(usuario, cancellationToken))
        {
            await _emailSender.EnviarAvisoCadastroExistenteAsync(usuario.Email, cancellationToken);
        }
    }
}
