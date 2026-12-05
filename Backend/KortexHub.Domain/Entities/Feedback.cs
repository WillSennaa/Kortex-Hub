namespace KortexHub.Domain.Entities;

public class Feedback
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public Guid? AdminId { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;
    public string? Resposta { get; set; }
    public DateTime EnviadoEm { get; set; }
    public DateTime? RespondidoEm { get; set; }
}