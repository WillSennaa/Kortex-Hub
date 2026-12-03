namespace KortexHub.Domain.Entities;

public class ChaveBackup
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public string? IdentificadorArquivoDrive { get; set; }
    public string? ResumoHash { get; set; }
    public DateTime? UltimoBackupEm { get; set; }
    public DateTime DataCriacao { get; set; }

    public Usuario? Usuario { get; set; }
}