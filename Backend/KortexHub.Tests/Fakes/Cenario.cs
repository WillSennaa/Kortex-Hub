using System.Text;
using KortexHub.Application.Services;
using KortexHub.Domain.Entities;
using KortexHub.Domain.Enums;
using KortexHub.Infrastructure.Configuracao;
using KortexHub.Infrastructure.Services;

namespace KortexHub.Tests.Fakes;

/// <summary>
/// Monta os use cases com repositórios em memória e os serviços reais de segurança
/// (hash de senha com poucas iterações, para os testes rodarem rápido).
/// </summary>
public class Cenario
{
    public const string SenhaPadrao = "SenhaForte123";

    public RelogioFalso Relogio { get; } = new();
    public UsuarioRepositoryFalso Usuarios { get; } = new();
    public RefreshTokenRepositoryFalso Tokens { get; } = new();
    public CodigoVerificacaoRepositoryFalso Codigos { get; } = new();
    public ChaveBackupRepositoryFalso ChavesBackup { get; } = new();
    public FeedbackRepositoryFalso Feedbacks { get; } = new();
    public NotificacaoRepositoryFalso Notificacoes { get; } = new();
    public EmailSenderFalso Email { get; } = new();
    public UnitOfWorkFalso UnitOfWork { get; } = new();

    public PasswordHasher PasswordHasher { get; } = new(iteracoes: 1_000);
    public TokenHasher TokenHasher { get; } = new(Encoding.UTF8.GetBytes("segredo-de-teste-com-mais-de-32-bytes!!"));
    public ChaveBackupProtector Protector { get; } = new(
        new Dictionary<short, byte[]> { [1] = Enumerable.Repeat((byte)7, 32).ToArray() },
        versaoAtual: 1);

    public JwtTokenService Jwt { get; }
    public EmissorSessao EmissorSessao { get; }
    public VerificadorCodigo VerificadorCodigo { get; }
    public VerificadorAdmin VerificadorAdmin { get; }

    public Cenario()
    {
        var jwtConfiguracao = new JwtConfiguracao
        {
            SecretKey = "chave-jwt-de-teste-com-mais-de-32-bytes!!",
            Issuer = "KortexHub.Api",
            Audience = "KortexHub.Mobile",
            AccessTokenMinutes = 15,
            RefreshTokenDays = 30
        };

        Jwt = new JwtTokenService(jwtConfiguracao, TokenHasher, Relogio);
        EmissorSessao = new EmissorSessao(Jwt, Tokens, Relogio);
        VerificadorCodigo = new VerificadorCodigo(Codigos, TokenHasher, Relogio);
        VerificadorAdmin = new VerificadorAdmin(Usuarios);
    }

    public Usuario CriarUsuario(string email = "caua@example.com", string senha = SenhaPadrao, bool admin = false)
    {
        var usuario = Usuario.Criar("Cauã", "Teste", email, PasswordHasher.GerarHash(senha), Relogio.AgoraUtc);
        if (admin)
        {
            usuario.PromoverAAdmin(Relogio.AgoraUtc);
        }

        Usuarios.Usuarios.Add(usuario);
        return usuario;
    }

    /// <summary>Cria um código válido e devolve o texto puro, como se tivesse chegado por e-mail.</summary>
    public string CriarCodigo(Usuario usuario, TipoCodigoVerificacao finalidade, string? novoEmail = null, string codigo = "123456")
    {
        Codigos.Codigos.Add(CodigoVerificacao.Criar(usuario.Id, finalidade, TokenHasher.HashCodigo(codigo), novoEmail, Relogio.AgoraUtc));
        return codigo;
    }
}
