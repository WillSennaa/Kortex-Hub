using KortexHub.Domain.Entities;

public class Usuario
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public DateTime DataCadastro { get; set; }
    public string Status { get; set; } = "ATIVO";
    public string TipoUsuario { get; set; } = "COMUM";
    public DateOnly? DataNascimento { get; set; }
    public string? NivelPermissao { get; set; }

    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<CodigoVerificacao> CodigosVerificacao { get; set; } = new List<CodigoVerificacao>();
    public ICollection<ChaveBackup> ChavesBackup { get; set; } = new List<ChaveBackup>();
    public ICollection<Feedback> FeedbacksEnviados { get; set; } = new List<Feedback>();
    public ICollection<Feedback> FeedbacksRespondidos { get; set; } = new List<Feedback>();
    public ICollection<NotificacaoSistema> NotificacoesCriadas { get; set; } = new List<NotificacaoSistema>();
}