using KortexHub.Domain.Entities;
using KortexHub.Domain.Enums;
using KortexHub.Domain.Exceptions;

namespace KortexHub.Tests.Domain;

public class UsuarioTests
{
    private static readonly DateTime Agora = new(2026, 12, 14, 12, 0, 0, DateTimeKind.Utc);

    private static Usuario NovoUsuario() => Usuario.Criar(" Cauã ", "Teste", "  Caua@Example.COM ", "hash", Agora);

    [Fact]
    public void Criar_NormalizaEmailENomeEComecaComoComumAtivo()
    {
        var usuario = NovoUsuario();

        Assert.Equal("caua@example.com", usuario.Email);
        Assert.Equal("Cauã", usuario.Nome);
        Assert.Equal(TipoUsuario.Comum, usuario.TipoUsuario);
        Assert.Equal(StatusUsuario.Ativo, usuario.Status);
        Assert.Null(usuario.NivelPermissao);
        Assert.False(usuario.EmailVerificado);
    }

    [Fact]
    public void AlterarNome_TiraEspacosEAtualizaAData()
    {
        var usuario = NovoUsuario();
        var depois = Agora.AddDays(1);

        usuario.AlterarNome("  Cauã ", " Brandão  ", depois);

        Assert.Equal("Cauã", usuario.Nome);
        Assert.Equal("Brandão", usuario.Sobrenome);
        Assert.Equal(depois, usuario.AtualizadoEm);
    }

    [Theory]
    [InlineData("", "Brandão")]
    [InlineData("Cauã", "   ")]
    public void AlterarNome_Vazio_LancaValidacaoENaoMuda(string nome, string sobrenome)
    {
        var usuario = NovoUsuario();

        Assert.Throws<ValidacaoException>(() => usuario.AlterarNome(nome, sobrenome, Agora));
        Assert.Equal("Cauã", usuario.Nome);
        Assert.Equal("Teste", usuario.Sobrenome);
    }

    [Fact]
    public void RegistrarFalhaLogin_BloqueiaNaQuintaFalhaPor15Minutos()
    {
        var usuario = NovoUsuario();

        for (var i = 0; i < 4; i++)
        {
            usuario.RegistrarFalhaLogin(Agora);
        }

        Assert.False(usuario.EstaBloqueado(Agora));

        usuario.RegistrarFalhaLogin(Agora);

        Assert.True(usuario.EstaBloqueado(Agora));
        Assert.True(usuario.EstaBloqueado(Agora.AddMinutes(14)));
        Assert.False(usuario.EstaBloqueado(Agora.AddMinutes(15)));
    }

    [Fact]
    public void RegistrarFalhaLogin_DepoisDoBloqueioVencido_RecomecaAContagem()
    {
        var usuario = NovoUsuario();
        for (var i = 0; i < 5; i++)
        {
            usuario.RegistrarFalhaLogin(Agora);
        }

        usuario.RegistrarFalhaLogin(Agora.AddMinutes(20));

        Assert.Equal(1, usuario.FalhasLogin);
        Assert.False(usuario.EstaBloqueado(Agora.AddMinutes(20)));
    }

    [Fact]
    public void RegistrarLoginBemSucedido_ZeraFalhasEReativaContaDesativada()
    {
        var usuario = NovoUsuario();
        usuario.RegistrarFalhaLogin(Agora);
        usuario.Desativar(Agora);

        var mudou = usuario.RegistrarLoginBemSucedido(Agora);

        Assert.True(mudou);
        Assert.Equal(0, usuario.FalhasLogin);
        Assert.True(usuario.EstaAtivo);
    }

    [Fact]
    public void PromoverERemoverAdmin_MantemAConstraintDoSti()
    {
        var usuario = NovoUsuario();

        usuario.PromoverAAdmin(Agora);
        Assert.True(usuario.EhAdmin);
        Assert.Equal(Usuario.NivelPermissaoPadrao, usuario.NivelPermissao);

        usuario.RemoverAdmin(Agora);
        Assert.False(usuario.EhAdmin);
        Assert.Null(usuario.NivelPermissao);
    }

    [Fact]
    public void PromoverAAdmin_ContaJaAdmin_LancaConflito()
    {
        var usuario = NovoUsuario();
        usuario.PromoverAAdmin(Agora);

        Assert.Throws<ConflitoException>(() => usuario.PromoverAAdmin(Agora));
    }
}
