namespace KortexHub.Domain.Entities;

public class RefreshToken
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public DateTime DataExpiracao { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime? DataRevogacao { get; set; }
    public string? Dispositivo { get; set; }

    public Usuario? Usuario { get; set; }
}