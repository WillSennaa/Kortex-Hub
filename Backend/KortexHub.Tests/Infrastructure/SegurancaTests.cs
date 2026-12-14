using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Text;
using KortexHub.Infrastructure.Services;
using KortexHub.Tests.Fakes;

namespace KortexHub.Tests.Infrastructure;

public class SegurancaTests
{
    [Fact]
    public void PasswordHasher_VerificaSenhaCertaERecusaErrada()
    {
        var hasher = new PasswordHasher(iteracoes: 1_000);
        var hash = hasher.GerarHash("SenhaForte123");

        Assert.True(hasher.Verificar("SenhaForte123", hash));
        Assert.False(hasher.Verificar("senhaforte123", hash));
        Assert.False(hasher.Verificar("SenhaForte123", "hash-corrompido"));
        Assert.False(hasher.Verificar("SenhaForte123", "1000.@@@.###"));
    }

    [Fact]
    public void PasswordHasher_PedeRehashDeHashComMenosIteracoes()
    {
        var antigo = new PasswordHasher(iteracoes: 1_000).GerarHash("SenhaForte123");
        var atual = new PasswordHasher(iteracoes: 2_000);

        Assert.True(atual.PrecisaRehash(antigo));
        Assert.True(atual.Verificar("SenhaForte123", antigo)); // continua aceitando o antigo
        Assert.False(atual.PrecisaRehash(atual.GerarHash("SenhaForte123")));
    }

    [Fact]
    public void PasswordHasher_PadraoUsa600MilIteracoes()
    {
        Assert.Equal(600_000, PasswordHasher.IteracoesPadrao);
    }

    [Fact]
    public void TokenHasher_CodigoDependeDoSegredoDoServidor()
    {
        var a = new TokenHasher(Encoding.UTF8.GetBytes("segredo-a-com-mais-de-32-bytes-aaaaaa"));
        var b = new TokenHasher(Encoding.UTF8.GetBytes("segredo-b-com-mais-de-32-bytes-bbbbbb"));

        var hash = a.HashCodigo("123456");

        Assert.NotEqual(hash, b.HashCodigo("123456"));
        Assert.True(a.CodigoConfere("123456", hash));
        Assert.False(a.CodigoConfere("654321", hash));
    }

    [Fact]
    public void TokenHasher_RecusaSegredoCurto()
    {
        Assert.Throws<InvalidOperationException>(() => new TokenHasher(Encoding.UTF8.GetBytes("curto")));
    }

    [Fact]
    public void ChaveBackupProtector_CifraEDecifraAChaveDoUsuario()
    {
        var protector = new Cenario().Protector;
        var usuarioId = Guid.NewGuid();
        var chave = protector.GerarChave();

        var cifrada = protector.Proteger(chave, usuarioId);

        Assert.Equal(32, chave.Length);
        Assert.NotEqual(chave, cifrada);
        Assert.Equal(chave, protector.Desproteger(cifrada, protector.VersaoAtual, usuarioId));
    }

    [Fact]
    public void ChaveBackupProtector_ChaveCifradaDeUmUsuarioNaoAbreParaOutro()
    {
        var protector = new Cenario().Protector;
        var cifrada = protector.Proteger(protector.GerarChave(), Guid.NewGuid());

        Assert.ThrowsAny<CryptographicException>(() => protector.Desproteger(cifrada, protector.VersaoAtual, Guid.NewGuid()));
    }

    [Fact]
    public void JwtTokenService_EmiteSubERoleComNomesCurtos()
    {
        var cenario = new Cenario();
        var admin = cenario.CriarUsuario(admin: true);

        var (token, expiracao) = cenario.Jwt.GerarAccessToken(admin);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);

        Assert.Equal(admin.Id.ToString(), jwt.Claims.First(c => c.Type == "sub").Value);
        Assert.Equal("ADMIN", jwt.Claims.First(c => c.Type == "role").Value);
        Assert.Equal(cenario.Relogio.AgoraUtc.AddMinutes(15), expiracao);
    }
}
