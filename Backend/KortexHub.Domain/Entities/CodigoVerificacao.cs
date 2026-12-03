namespace KortexHub.Domain.Entities;

public class CodigoVerificacao
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public string CodigoHash { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public DateTime DataExpiracao { get; set; }
    public DateTime? DataUso { get; set; }
    public DateTime DataCriacao { get; set; }

    public Usuario? Usuario { get; set; }
}