namespace KortexHub.Domain.Entities;

public class NotificacaoSistema
{
    public Guid Id { get; set; }
    public Guid AdminId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Conteudo { get; set; } = string.Empty;
    public DateTime DataCriacao { get; set; }
    public DateTime? DataExpiracao { get; set; }

    public Usuario? Admin { get; set; }
}