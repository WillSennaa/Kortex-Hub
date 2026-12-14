using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.UseCases.Auth;
using KortexHub.Domain.Exceptions;
using KortexHub.Tests.Fakes;

namespace KortexHub.Tests.Application;

public class AuthUseCasesTests
{
    private readonly Cenario _cenario = new();

    private LoginUseCase Login() => new(_cenario.Usuarios, _cenario.PasswordHasher, _cenario.EmissorSessao, _cenario.Relogio);

    private RefreshTokenUseCase Refresh() => new(_cenario.Usuarios, _cenario.Tokens, _cenario.TokenHasher, _cenario.EmissorSessao, _cenario.UnitOfWork, _cenario.Relogio);

    private RegistrarUsuarioUseCase Registrar() => new(_cenario.Usuarios, _cenario.PasswordHasher, _cenario.Email, _cenario.Relogio);

    [Fact]
    public async Task Login_ComSenhaCerta_EmiteSessaoEGuardaSoOHashDoRefreshToken()
    {
        _cenario.CriarUsuario();

        var resposta = await Login().ExecutarAsync(new LoginRequest("CAUA@example.com", Cenario.SenhaPadrao, "Android"));

        var salvo = Assert.Single(_cenario.Tokens.Tokens);
        Assert.NotEqual(resposta.RefreshToken, salvo.TokenHash);
        Assert.Equal(_cenario.TokenHasher.HashRefreshToken(resposta.RefreshToken), salvo.TokenHash);
        Assert.Equal("COMUM", resposta.Usuario.TipoUsuario);
    }

    [Fact]
    public async Task Login_EmailInexistenteSenhaErradaEContaBloqueada_TemAMesmaMensagem()
    {
        var usuario = _cenario.CriarUsuario();
        var login = Login();

        var inexistente = await Assert.ThrowsAsync<NaoAutorizadoException>(() =>
            login.ExecutarAsync(new LoginRequest("ninguem@example.com", "x", null)));

        for (var i = 0; i < 5; i++)
        {
            await Assert.ThrowsAsync<NaoAutorizadoException>(() =>
                login.ExecutarAsync(new LoginRequest(usuario.Email, "errada", null)));
        }

        // Bloqueada: nem a senha certa entra, e a mensagem não revela o bloqueio (RN35).
        var bloqueada = await Assert.ThrowsAsync<NaoAutorizadoException>(() =>
            login.ExecutarAsync(new LoginRequest(usuario.Email, Cenario.SenhaPadrao, null)));

        Assert.Equal(LoginUseCase.MensagemFalha, inexistente.Message);
        Assert.Equal(LoginUseCase.MensagemFalha, bloqueada.Message);
        Assert.True(usuario.EstaBloqueado(_cenario.Relogio.AgoraUtc));
    }

    [Fact]
    public async Task Login_DepoisDos15Minutos_EntraEZeraAsFalhas()
    {
        var usuario = _cenario.CriarUsuario();
        for (var i = 0; i < 5; i++)
        {
            usuario.RegistrarFalhaLogin(_cenario.Relogio.AgoraUtc);
        }

        _cenario.Relogio.Avancar(TimeSpan.FromMinutes(15));
        await Login().ExecutarAsync(new LoginRequest(usuario.Email, Cenario.SenhaPadrao, null));

        Assert.Equal(0, usuario.FalhasLogin);
    }

    [Fact]
    public async Task Login_ComHashAntigo_RefazOHashComMaisIteracoes()
    {
        var usuario = _cenario.CriarUsuario();
        var hashAntigo = new KortexHub.Infrastructure.Services.PasswordHasher(iteracoes: 500).GerarHash(Cenario.SenhaPadrao);
        usuario.DefinirSenha(hashAntigo, _cenario.Relogio.AgoraUtc);

        await Login().ExecutarAsync(new LoginRequest(usuario.Email, Cenario.SenhaPadrao, null));

        Assert.NotEqual(hashAntigo, usuario.SenhaHash);
        Assert.False(_cenario.PasswordHasher.PrecisaRehash(usuario.SenhaHash));
    }

    [Fact]
    public async Task Refresh_RotacionaOToken()
    {
        var usuario = _cenario.CriarUsuario();
        var sessao = await Login().ExecutarAsync(new LoginRequest(usuario.Email, Cenario.SenhaPadrao, null));

        var nova = await Refresh().ExecutarAsync(new RefreshTokenRequest(sessao.RefreshToken, null));

        Assert.NotEqual(sessao.RefreshToken, nova.RefreshToken);
        var antigo = _cenario.Tokens.Tokens[0];
        Assert.NotNull(antigo.RevogadoEm);
        Assert.Equal(_cenario.Tokens.Tokens[1].Id, antigo.SubstituidoPor);
    }

    [Fact]
    public async Task Refresh_ReusoDeTokenRotacionado_DerrubaTodasAsSessoes()
    {
        var usuario = _cenario.CriarUsuario();
        var sessao = await Login().ExecutarAsync(new LoginRequest(usuario.Email, Cenario.SenhaPadrao, null));
        var refresh = Refresh();

        var legitima = await refresh.ExecutarAsync(new RefreshTokenRequest(sessao.RefreshToken, null));

        // Alguém reapresenta o token antigo (roubado).
        await Assert.ThrowsAsync<NaoAutorizadoException>(() =>
            refresh.ExecutarAsync(new RefreshTokenRequest(sessao.RefreshToken, null)));

        Assert.All(_cenario.Tokens.Tokens, t => Assert.NotNull(t.RevogadoEm));

        // A sessão "legítima" também caiu: a pessoa precisa entrar de novo.
        await Assert.ThrowsAsync<NaoAutorizadoException>(() =>
            refresh.ExecutarAsync(new RefreshTokenRequest(legitima.RefreshToken, null)));
    }

    [Fact]
    public async Task Refresh_ContaDesativada_Recusa()
    {
        var usuario = _cenario.CriarUsuario();
        var sessao = await Login().ExecutarAsync(new LoginRequest(usuario.Email, Cenario.SenhaPadrao, null));
        usuario.Desativar(_cenario.Relogio.AgoraUtc);

        await Assert.ThrowsAsync<NaoAutorizadoException>(() =>
            Refresh().ExecutarAsync(new RefreshTokenRequest(sessao.RefreshToken, null)));
    }

    [Fact]
    public async Task Registrar_EmailNovo_CriaContaComumENaoEnviaAviso()
    {
        await Registrar().ExecutarAsync(new RegistrarUsuarioRequest("Cauã", "Teste", " Novo@Example.com ", Cenario.SenhaPadrao));

        var criado = Assert.Single(_cenario.Usuarios.Usuarios);
        Assert.Equal("novo@example.com", criado.Email);
        Assert.False(criado.EhAdmin);
        Assert.Empty(_cenario.Email.AvisosCadastroExistente);
    }

    [Fact]
    public async Task Registrar_EmailRepetido_NaoRevelaNemAlteraAContaEAvisaODono()
    {
        var existente = _cenario.CriarUsuario("caua@example.com");
        var hashOriginal = existente.SenhaHash;

        // RN35: não lança exceção, então a resposta é igual à de um cadastro novo.
        await Registrar().ExecutarAsync(new RegistrarUsuarioRequest("Outro", "Nome", " CAUA@example.com ", "OutraSenha456"));

        Assert.Same(existente, Assert.Single(_cenario.Usuarios.Usuarios));
        Assert.Equal(hashOriginal, existente.SenhaHash);
        Assert.Equal("caua@example.com", Assert.Single(_cenario.Email.AvisosCadastroExistente));
    }
}
