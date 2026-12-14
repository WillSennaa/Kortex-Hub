using KortexHub.Application.DTOs.Admin;
using KortexHub.Application.DTOs.Comunicacao;
using KortexHub.Application.UseCases.Admin;
using KortexHub.Application.UseCases.Backup;
using KortexHub.Application.UseCases.Comunicacao;
using KortexHub.Domain.Exceptions;
using KortexHub.Tests.Fakes;

namespace KortexHub.Tests.Application;

public class AdminEComunicacaoTests
{
    private readonly Cenario _cenario = new();

    [Fact]
    public async Task AdminRebaixado_PerdeOAcessoNaHora_MesmoComTokenValido()
    {
        var admin = _cenario.CriarUsuario("adm@example.com", admin: true);
        _cenario.CriarUsuario("outro.adm@example.com", admin: true);
        admin.RemoverAdmin(_cenario.Relogio.AgoraUtc);
        var listar = new ListarAdministradoresUseCase(_cenario.Usuarios, _cenario.VerificadorAdmin);

        await Assert.ThrowsAsync<AcessoNegadoException>(() => listar.ExecutarAsync(admin.Id));
    }

    [Fact]
    public async Task RemoverAdmin_UltimoAdminAtivo_EhBarrado()
    {
        var admin = _cenario.CriarUsuario(admin: true);
        var remover = new RemoverAdminUseCase(_cenario.Usuarios, _cenario.VerificadorAdmin, _cenario.Relogio);

        await Assert.ThrowsAsync<RegraNegocioException>(() => remover.ExecutarAsync(admin.Id, admin.Id));
        Assert.True(admin.EhAdmin);
    }

    [Fact]
    public async Task PromoverERemoverAdmin_ComDoisAdmins_Funciona()
    {
        var admin = _cenario.CriarUsuario("adm@example.com", admin: true);
        var comum = _cenario.CriarUsuario("comum@example.com");
        var promover = new PromoverAdminUseCase(_cenario.Usuarios, _cenario.VerificadorAdmin, _cenario.Relogio);
        var remover = new RemoverAdminUseCase(_cenario.Usuarios, _cenario.VerificadorAdmin, _cenario.Relogio);

        await promover.ExecutarAsync(admin.Id, new PromoverAdminRequest("COMUM@example.com"));
        Assert.True(comum.EhAdmin);

        await remover.ExecutarAsync(admin.Id, admin.Id); // agora não é mais o último
        Assert.False(admin.EhAdmin);
    }

    [Fact]
    public async Task PromoverAdmin_EmailSemConta_LancaNaoEncontrado()
    {
        var admin = _cenario.CriarUsuario(admin: true);
        var promover = new PromoverAdminUseCase(_cenario.Usuarios, _cenario.VerificadorAdmin, _cenario.Relogio);

        await Assert.ThrowsAsync<NaoEncontradoException>(() =>
            promover.ExecutarAsync(admin.Id, new PromoverAdminRequest("ninguem@example.com")));
    }

    [Fact]
    public async Task Feedbacks_AdminListaPendentesEResponde_UsuarioVeAResposta()
    {
        var admin = _cenario.CriarUsuario("adm@example.com", admin: true);
        var usuario = _cenario.CriarUsuario("user@example.com");
        var criar = new CriarFeedbackUseCase(_cenario.Feedbacks, _cenario.Relogio);
        var listar = new ListarFeedbacksUseCase(_cenario.Feedbacks, _cenario.VerificadorAdmin);
        var responder = new ResponderFeedbackUseCase(_cenario.Feedbacks, _cenario.VerificadorAdmin, _cenario.Relogio);
        var meus = new ListarMeusFeedbacksUseCase(_cenario.Feedbacks);

        var enviado = await criar.ExecutarAsync(usuario.Id, new CriarFeedbackRequest("bug", "O app fechou sozinho."));
        var pendentes = await listar.ExecutarAsync(admin.Id, "pendentes", 1, 20);
        await responder.ExecutarAsync(admin.Id, enviado.Id, new ResponderFeedbackRequest("Corrigido na próxima versão."));

        Assert.Equal("BUG", enviado.Tipo);
        Assert.Equal(enviado.Id, Assert.Single(pendentes).Id);
        Assert.Empty(await listar.ExecutarAsync(admin.Id, "pendentes", 1, 20));
        var meu = Assert.Single(await meus.ExecutarAsync(usuario.Id));
        Assert.Equal("RESPONDIDO", meu.Status);
        Assert.Equal("Corrigido na próxima versão.", meu.Resposta);
    }

    [Fact]
    public async Task CriarFeedback_PassouDoLimitePorHora_LancaLimiteExcedido_EUmaHoraDepoisLibera()
    {
        var usuario = _cenario.CriarUsuario();
        var criar = new CriarFeedbackUseCase(_cenario.Feedbacks, _cenario.Relogio);
        for (var i = 0; i < CriarFeedbackUseCase.MaxFeedbacksPorHora; i++)
        {
            await criar.ExecutarAsync(usuario.Id, new CriarFeedbackRequest("SUGESTAO", $"Sugestão {i}"));
        }

        await Assert.ThrowsAsync<LimiteExcedidoException>(() =>
            criar.ExecutarAsync(usuario.Id, new CriarFeedbackRequest("SUGESTAO", "Mais uma")));

        // Um segundo além da hora: no instante exato de 1 hora os envios ainda contam (>=).
        _cenario.Relogio.Avancar(TimeSpan.FromHours(1) + TimeSpan.FromSeconds(1));
        await criar.ExecutarAsync(usuario.Id, new CriarFeedbackRequest("SUGESTAO", "Depois de uma hora"));
        Assert.Equal(CriarFeedbackUseCase.MaxFeedbacksPorHora + 1, _cenario.Feedbacks.Feedbacks.Count);
    }

    [Fact]
    public async Task CriarFeedback_TipoInvalido_LancaValidacao()
    {
        var criar = new CriarFeedbackUseCase(_cenario.Feedbacks, _cenario.Relogio);

        await Assert.ThrowsAsync<ValidacaoException>(() =>
            criar.ExecutarAsync(Guid.NewGuid(), new CriarFeedbackRequest("ELOGIO", "Muito bom!")));
    }

    [Fact]
    public async Task CriarNotificacao_ConverteADataComFusoParaUtc()
    {
        var admin = _cenario.CriarUsuario(admin: true);
        var criar = new CriarNotificacaoUseCase(_cenario.Notificacoes, _cenario.VerificadorAdmin, _cenario.Relogio);
        var brasilia = new DateTimeOffset(2026, 12, 31, 23, 59, 0, TimeSpan.FromHours(-3));

        var aviso = await criar.ExecutarAsync(admin.Id, new CriarNotificacaoRequest("Aviso", "Texto", brasilia));

        Assert.Equal(new DateTime(2027, 1, 1, 2, 59, 0, DateTimeKind.Utc), aviso.ExpiraEmUtc);
    }

    [Fact]
    public async Task EncerrarNotificacao_SomeDaListaDeAtivas()
    {
        var admin = _cenario.CriarUsuario(admin: true);
        var criar = new CriarNotificacaoUseCase(_cenario.Notificacoes, _cenario.VerificadorAdmin, _cenario.Relogio);
        var encerrar = new EncerrarNotificacaoUseCase(_cenario.Notificacoes, _cenario.VerificadorAdmin, _cenario.Relogio);
        var listar = new ListarNotificacoesAtivasUseCase(_cenario.Notificacoes, _cenario.Relogio);

        var aviso = await criar.ExecutarAsync(admin.Id, new CriarNotificacaoRequest("Aviso", "Texto", null));
        _cenario.Relogio.Avancar(TimeSpan.FromMinutes(1));
        await encerrar.ExecutarAsync(admin.Id, aviso.Id);

        Assert.Empty(await listar.ExecutarAsync());
    }

    [Fact]
    public async Task Backup_AtivarDuasVezesDevolveAMesmaChave_EObterFuncionaDepois()
    {
        var usuario = _cenario.CriarUsuario();
        var obter = new ObterChaveBackupUseCase(_cenario.ChavesBackup, _cenario.Protector, _cenario.Relogio);
        var ativar = new AtivarBackupUseCase(_cenario.Usuarios, _cenario.ChavesBackup, _cenario.Protector, obter, _cenario.Relogio);

        await Assert.ThrowsAsync<NaoEncontradoException>(() => obter.ExecutarAsync(usuario.Id));

        var primeira = await ativar.ExecutarAsync(usuario.Id);
        var segunda = await ativar.ExecutarAsync(usuario.Id);
        var restaurada = await obter.ExecutarAsync(usuario.Id);

        Assert.Equal(32, Convert.FromBase64String(primeira.Chave).Length);
        Assert.Equal(primeira.Chave, segunda.Chave);
        Assert.Equal(primeira.Chave, restaurada.Chave);
        Assert.NotEqual(Convert.FromBase64String(primeira.Chave), _cenario.ChavesBackup.Chaves.Single().ChaveCifrada);
    }

    [Fact]
    public async Task Backup_RotacaoDaChaveMestra_ReenvelopaSemMudarAChaveDoUsuario()
    {
        var usuario = _cenario.CriarUsuario();
        var obterV1 = new ObterChaveBackupUseCase(_cenario.ChavesBackup, _cenario.Protector, _cenario.Relogio);
        var ativar = new AtivarBackupUseCase(_cenario.Usuarios, _cenario.ChavesBackup, _cenario.Protector, obterV1, _cenario.Relogio);
        var original = await ativar.ExecutarAsync(usuario.Id);

        var protectorV2 = new KortexHub.Infrastructure.Services.ChaveBackupProtector(
            new Dictionary<short, byte[]>
            {
                [1] = Enumerable.Repeat((byte)7, 32).ToArray(),
                [2] = Enumerable.Repeat((byte)9, 32).ToArray()
            },
            versaoAtual: 2);
        var obterV2 = new ObterChaveBackupUseCase(_cenario.ChavesBackup, protectorV2, _cenario.Relogio);

        var depois = await obterV2.ExecutarAsync(usuario.Id);

        Assert.Equal(original.Chave, depois.Chave);
        Assert.Equal(2, _cenario.ChavesBackup.Chaves.Single().Versao);
    }
}
