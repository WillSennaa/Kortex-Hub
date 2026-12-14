using KortexHub.Domain.Common;
using KortexHub.Domain.Enums;

namespace KortexHub.Tests.Domain;

public class CodigoEnumTests
{
    [Theory]
    [InlineData(TipoCodigoVerificacao.ConfirmarEmail, "CONFIRMAR_EMAIL")]
    [InlineData(TipoCodigoVerificacao.TrocarEmail, "TROCAR_EMAIL")]
    [InlineData(TipoCodigoVerificacao.RecuperarSenha, "RECUPERAR_SENHA")]
    [InlineData(TipoCodigoVerificacao.ExcluirConta, "EXCLUIR_CONTA")]
    public void ParaCodigo_GeraOsValoresDosChecksDoBanco(TipoCodigoVerificacao valor, string esperado)
    {
        Assert.Equal(esperado, valor.ParaCodigo());
        Assert.Equal(valor, CodigoEnum.DeCodigo<TipoCodigoVerificacao>(esperado));
    }

    [Fact]
    public void ParaCodigo_PerfisEStatus()
    {
        Assert.Equal("ADMIN", TipoUsuario.Admin.ParaCodigo());
        Assert.Equal("COMUM", TipoUsuario.Comum.ParaCodigo());
        Assert.Equal("INATIVO", StatusUsuario.Inativo.ParaCodigo());
        Assert.Equal("SUGESTAO", TipoFeedback.Sugestao.ParaCodigo());
    }

    [Theory]
    [InlineData(" sugestao ", true)]
    [InlineData("BUG", true)]
    [InlineData("ELOGIO", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void TentarConverter_AceitaMaiusculasEMinusculas(string? texto, bool valido)
    {
        Assert.Equal(valido, CodigoEnum.TentarConverter<TipoFeedback>(texto, out _));
    }
}
