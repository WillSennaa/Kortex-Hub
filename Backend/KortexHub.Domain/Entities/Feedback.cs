namespace KortexHub.Domain.Entities;

public class Feedback
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public Guid? AdminId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;
    public DateTime DataEnvio { get; set; }
    public bool Respondido { get; set; }

    public Usuario? Usuario { get; set; }
    public Usuario? Admin { get; set; }
}