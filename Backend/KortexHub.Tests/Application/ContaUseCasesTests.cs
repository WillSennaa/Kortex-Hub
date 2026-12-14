using KortexHub.Application.DTOs.Conta;
using KortexHub.Application.UseCases.Conta;
using KortexHub.Domain.Enums;
using KortexHub.Domain.Exceptions;
using KortexHub.Tests.Fakes;

namespace KortexHub.Tests.Application;

public class ContaUseCasesTests
{
    private readonly Cenario _cenario = new();

    private SolicitarCodigoVerificacaoUseCase SolicitarCodigo() =>
        new(_cenario.Usuarios, _cenario.Codigos, _cenario.TokenHasher, _cenario.Email, _cenario.Relogio);

    [Fact]
    public async Task ObterConta_DevolveOsDadosDaContaLogada()
    {
        var usuario = _cenario.CriarUsuario("caua@example.com");

        var dados = await new ObterContaUseCase(_cenario.Usuarios).ExecutarAsync(usuario.Id);

        Assert.Equal(usuario.Id, dados.Id);
        Assert.Equal("caua@example.com", dados.Email);
        Assert.Equal("COMUM", dados.TipoUsuario);
    }

    [Fact]
    public async Task ObterConta_ContaQueNaoExisteMais_LancaNaoAutorizado()
    {
        await Assert.ThrowsAsync<NaoAutorizadoException>(() =>
            new ObterContaUseCase(_cenario.Usuarios).ExecutarAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task AlterarNome_GravaEDevolveOsDadosAtualizados()
    {
        var usuario = _cenario.CriarUsuario();
        var alterar = new AlterarNomeUseCase(_cenario.Usuarios, _cenario.Relogio);

        var dados = await alterar.ExecutarAsync(usuario.Id, new AlterarNomeRequest(" Cauã ", " Brandão "));

        Assert.Equal("Cauã", dados.Nome);
        Assert.Equal("Brandão", dados.Sobrenome);
        Assert.Equal(1, _cenario.Usuarios.Atualizacoes);
    }

    [Fact]
    public async Task SolicitarCodigo_TrocarEmail_EnviaParaOEmailNovo()
    {
        var usuario = _cenario.CriarUsuario("antigo@example.com");

        await SolicitarCodigo().SolicitarAsync(usuario.Id, new SolicitarCodigoRequest("TROCAR_EMAIL", "Novo@Example.com"));

        var enviado = Assert.Single(_cenario.Email.Enviados);
        Assert.Equal("novo@example.com", enviado.Destino);
        Assert.Equal("novo@example.com", _cenario.Codigos.Codigos.Single().NovoEmail);
    }

    [Fact]
    public async Task SolicitarCodigo_GuardaSoOHashDoCodigo()
    {
        var usuario = _cenario.CriarUsuario();

        await SolicitarCodigo().SolicitarAsync(usuario.Id, new SolicitarCodigoRequest("TROCAR_SENHA"));

        var enviado = Assert.Single(_cenario.Email.Enviados);
        var salvo = Assert.Single(_cenario.Codigos.Codigos);
        Assert.Matches(@"^\d{6}$", enviado.Codigo);
        Assert.NotEqual(enviado.Codigo, salvo.CodigoHash);
        Assert.True(_cenario.TokenHasher.CodigoConfere(enviado.Codigo, salvo.CodigoHash));
    }

    [Fact]
    public async Task SolicitarCodigo_NovoCodigoInvalidaOAnterior()
    {
        var usuario = _cenario.CriarUsuario();
        var solicitar = SolicitarCodigo();

        await solicitar.SolicitarAsync(usuario.Id, new SolicitarCodigoRequest("TROCAR_SENHA"));
        await solicitar.SolicitarAsync(usuario.Id, new SolicitarCodigoRequest("TROCAR_SENHA"));

        Assert.Single(_cenario.Codigos.Codigos, c => c.EstaValido(_cenario.Relogio.AgoraUtc));
    }

    [Fact]
    public async Task SolicitarCodigo_SextoPedidoNaMesmaHora_LancaLimiteExcedido()
    {
        var usuario = _cenario.CriarUsuario();
        var solicitar = SolicitarCodigo();

        for (var i = 0; i < SolicitarCodigoVerificacaoUseCase.MaxCodigosPorHora; i++)
        {
            await solicitar.SolicitarAsync(usuario.Id, new SolicitarCodigoRequest("EXCLUIR_CONTA"));
        }

        await Assert.ThrowsAsync<LimiteExcedidoException>(() =>
            solicitar.SolicitarAsync(usuario.Id, new SolicitarCodigoRequest("EXCLUIR_CONTA")));

        // Passada a janela de uma hora, volta a poder pedir.
        _cenario.Relogio.Avancar(TimeSpan.FromMinutes(61));
        await solicitar.SolicitarAsync(usuario.Id, new SolicitarCodigoRequest("EXCLUIR_CONTA"));
    }

    [Fact]
    public async Task SolicitarRecuperacao_EmailInexistenteOuLimite_NaoRevelaNada()
    {
        var usuario = _cenario.CriarUsuario();
        var solicitar = SolicitarCodigo();

        await solicitar.SolicitarRecuperacaoSenhaAsync(new SolicitarRecuperacaoSenhaRequest("ninguem@example.com"));
        Assert.Empty(_cenario.Email.Enviados);

        for (var i = 0; i < SolicitarCodigoVerificacaoUseCase.MaxCodigosPorHora + 3; i++)
        {
            await solicitar.SolicitarRecuperacaoSenhaAsync(new SolicitarRecuperacaoSenhaRequest(usuario.Email));
        }

        Assert.Equal(SolicitarCodigoVerificacaoUseCase.MaxCodigosPorHora, _cenario.Email.Enviados.Count);
    }

    [Fact]
    public async Task SolicitarCodigo_FinalidadeDeRecuperacaoNaoServeParaUsuarioLogado()
    {
        var usuario = _cenario.CriarUsuario();

        await Assert.ThrowsAsync<ValidacaoException>(() =>
            SolicitarCodigo().SolicitarAsync(usuario.Id, new SolicitarCodigoRequest("RECUPERAR_SENHA")));
    }

    [Fact]
    public async Task AlterarEmail_UsaOEmailDoCodigoEMarcaComoVerificado()
    {
        var usuario = _cenario.CriarUsuario("antigo@example.com");
        var codigo = _cenario.CriarCodigo(usuario, TipoCodigoVerificacao.TrocarEmail, "novo@example.com");
        var alterar = new AlterarEmailUseCase(_cenario.Usuarios, _cenario.VerificadorCodigo, _cenario.Relogio);

        var dto = await alterar.ExecutarAsync(usuario.Id, new AlterarEmailRequest(codigo));

        Assert.Equal("novo@example.com", dto.Email);
        Assert.True(dto.EmailVerificado);
    }

    [Fact]
    public async Task CodigoErrado_SomaTentativaECaiNaQuinta()
    {
        var usuario = _cenario.CriarUsuario();
        _cenario.CriarCodigo(usuario, TipoCodigoVerificacao.ConfirmarEmail, codigo: "111111");
        var confirmar = new ConfirmarEmailUseCase(_cenario.Usuarios, _cenario.VerificadorCodigo, _cenario.Relogio);

        for (var i = 0; i < 5; i++)
        {
            await Assert.ThrowsAsync<ValidacaoException>(() =>
                confirmar.ExecutarAsync(usuario.Id, new ConfirmarEmailRequest("999999")));
        }

        // Esgotado: nem o código certo vale mais.
        await Assert.ThrowsAsync<ValidacaoException>(() =>
            confirmar.ExecutarAsync(usuario.Id, new ConfirmarEmailRequest("111111")));
        Assert.False(usuario.EmailVerificado);
    }

    [Fact]
    public async Task CodigoCerto_NaoPodeSerUsadoDuasVezes()
    {
        var usuario = _cenario.CriarUsuario();
        var codigo = _cenario.CriarCodigo(usuario, TipoCodigoVerificacao.TrocarSenha);
        var alterar = new AlterarSenhaUseCase(_cenario.Usuarios, _cenario.Tokens, _cenario.PasswordHasher,
            _cenario.VerificadorCodigo, _cenario.EmissorSessao, _cenario.UnitOfWork, _cenario.Relogio);

        await alterar.ExecutarAsync(usuario.Id, new AlterarSenhaRequest(codigo, "NovaSenha456"));

        await Assert.ThrowsAsync<ValidacaoException>(() =>
            alterar.ExecutarAsync(usuario.Id, new AlterarSenhaRequest(codigo, "OutraSenha789")));
    }

    [Fact]
    public async Task AlterarSenha_DerrubaAsSessoesAntigasEDevolveUmaNova()
    {
        var usuario = _cenario.CriarUsuario();
        await _cenario.EmissorSessao.EmitirAsync(usuario, "Celular roubado");
        var codigo = _cenario.CriarCodigo(usuario, TipoCodigoVerificacao.TrocarSenha);
        var alterar = new AlterarSenhaUseCase(_cenario.Usuarios, _cenario.Tokens, _cenario.PasswordHasher,
            _cenario.VerificadorCodigo, _cenario.EmissorSessao, _cenario.UnitOfWork, _cenario.Relogio);

        var nova = await alterar.ExecutarAsync(usuario.Id, new AlterarSenhaRequest(codigo, "NovaSenha456"));

        Assert.NotNull(_cenario.Tokens.Tokens[0].RevogadoEm);
        Assert.True(_cenario.Tokens.Tokens.Single(t => t.TokenHash == _cenario.TokenHasher.HashRefreshToken(nova.RefreshToken))
            .EstaAtivo(_cenario.Relogio.AgoraUtc));
        Assert.True(_cenario.PasswordHasher.Verificar("NovaSenha456", usuario.SenhaHash));
        Assert.Equal(1, _cenario.UnitOfWork.Transacoes);
    }

    [Fact]
    public async Task AlterarSenha_CodigoErrado_ContaATentativaENaoAbreTransacao()
    {
        var usuario = _cenario.CriarUsuario();
        _cenario.CriarCodigo(usuario, TipoCodigoVerificacao.TrocarSenha);
        var alterar = new AlterarSenhaUseCase(_cenario.Usuarios, _cenario.Tokens, _cenario.PasswordHasher,
            _cenario.VerificadorCodigo, _cenario.EmissorSessao, _cenario.UnitOfWork, _cenario.Relogio);

        await Assert.ThrowsAsync<ValidacaoException>(() =>
            alterar.ExecutarAsync(usuario.Id, new AlterarSenhaRequest("000000", "NovaSenha456")));

        // A tentativa fica fora da transação para não ser desfeita junto com o erro.
        Assert.Equal((short)1, _cenario.Codigos.Codigos.Single().Tentativas);
        Assert.Equal(0, _cenario.UnitOfWork.Transacoes);
    }

    [Fact]
    public async Task RecuperarSenha_DerrubaAsSessoesEDesbloqueiaOLogin()
    {
        var usuario = _cenario.CriarUsuario();
        await _cenario.EmissorSessao.EmitirAsync(usuario, null);
        for (var i = 0; i < 5; i++)
        {
            usuario.RegistrarFalhaLogin(_cenario.Relogio.AgoraUtc);
        }

        var codigo = _cenario.CriarCodigo(usuario, TipoCodigoVerificacao.RecuperarSenha);
        var recuperar = new RecuperarSenhaUseCase(_cenario.Usuarios, _cenario.Tokens, _cenario.PasswordHasher,
            _cenario.VerificadorCodigo, _cenario.UnitOfWork, _cenario.Relogio);

        await recuperar.ExecutarAsync(new RecuperarSenhaRequest(usuario.Email, codigo, "NovaSenha456"));

        Assert.All(_cenario.Tokens.Tokens, t => Assert.NotNull(t.RevogadoEm));
        Assert.False(usuario.EstaBloqueado(_cenario.Relogio.AgoraUtc));
    }

    [Fact]
    public async Task ExcluirConta_UltimoAdmin_EhBarradoAntesDeGastarOCodigo()
    {
        var admin = _cenario.CriarUsuario(admin: true);
        var codigo = _cenario.CriarCodigo(admin, TipoCodigoVerificacao.ExcluirConta);
        var excluir = new ExcluirContaUseCase(_cenario.Usuarios, _cenario.PasswordHasher, _cenario.VerificadorCodigo);

        await Assert.ThrowsAsync<RegraNegocioException>(() =>
            excluir.ExecutarAsync(admin.Id, new ExcluirContaRequest(codigo, Cenario.SenhaPadrao)));

        Assert.Contains(admin, _cenario.Usuarios.Usuarios);
        Assert.True(_cenario.Codigos.Codigos.Single().EstaValido(_cenario.Relogio.AgoraUtc));
    }

    [Fact]
    public async Task DesativarConta_EncerraSessoes_ELoginReativa()
    {
        var usuario = _cenario.CriarUsuario();
        await _cenario.EmissorSessao.EmitirAsync(usuario, null);
        var desativar = new DesativarContaUseCase(_cenario.Usuarios, _cenario.Tokens, _cenario.PasswordHasher, _cenario.UnitOfWork, _cenario.Relogio);

        await desativar.ExecutarAsync(usuario.Id, new DesativarContaRequest(Cenario.SenhaPadrao));

        Assert.False(usuario.EstaAtivo);
        Assert.NotNull(_cenario.Tokens.Tokens[0].RevogadoEm);

        var login = new KortexHub.Application.UseCases.Auth.LoginUseCase(
            _cenario.Usuarios, _cenario.PasswordHasher, _cenario.EmissorSessao, _cenario.Relogio);
        await login.ExecutarAsync(new KortexHub.Application.DTOs.Auth.LoginRequest(usuario.Email, Cenario.SenhaPadrao, null));

        Assert.True(usuario.EstaAtivo);
    }
}
