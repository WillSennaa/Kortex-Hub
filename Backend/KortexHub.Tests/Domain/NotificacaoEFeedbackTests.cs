using KortexHub.Domain.Entities;
using KortexHub.Domain.Enums;
using KortexHub.Domain.Exceptions;

namespace KortexHub.Tests.Domain;

public class NotificacaoEFeedbackTests
{
    private static readonly DateTime Agora = new(2026, 12, 14, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Notificacao_ComExpiracaoNoPassado_LancaValidacao()
    {
        Assert.Throws<ValidacaoException>(() =>
            NotificacaoSistema.Criar(Guid.NewGuid(), "Título", "Texto", Agora.AddMinutes(-1), Agora));
    }

    [Fact]
    public void Notificacao_Encerrar_DeixaDeEstarAtivaENaoEncerraDuasVezes()
    {
        var aviso = NotificacaoSistema.Criar(Guid.NewGuid(), "Título", "Texto", null, Agora);

        aviso.Encerrar(Agora.AddHours(1));

        Assert.False(aviso.EstaAtiva(Agora.AddHours(1)));
        Assert.Throws<ConflitoException>(() => aviso.Encerrar(Agora.AddHours(2)));
    }

    [Fact]
    public void Feedback_RespostaGravaAdminEData_ENaoRespondeDuasVezes()
    {
        var feedback = Feedback.Criar(Guid.NewGuid(), TipoFeedback.Bug, " Travou ", Agora);
        var adminId = Guid.NewGuid();

        feedback.Responder(adminId, "Corrigido!", Agora);

        Assert.Equal("Travou", feedback.Mensagem);
        Assert.Equal(adminId, feedback.AdminId);
        Assert.Equal(Agora, feedback.RespondidoEm);
        Assert.Throws<ConflitoException>(() => feedback.Responder(adminId, "De novo", Agora));
    }

    [Fact]
    public void CodigoVerificacao_TrocarEmailExigeNovoEmail()
    {
        Assert.Throws<ValidacaoException>(() =>
            CodigoVerificacao.Criar(Guid.NewGuid(), TipoCodigoVerificacao.TrocarEmail, "hash", null, Agora));
        Assert.Throws<ValidacaoException>(() =>
            CodigoVerificacao.Criar(Guid.NewGuid(), TipoCodigoVerificacao.TrocarSenha, "hash", "x@y.com", Agora));
    }
}
