namespace KortexHub.Domain.Entities;

public class CodigoVerificacao
{
    public Guid Id { get; set; }
    public Guid UsuarioId { get; set; }
    public string Finalidade { get; set; } = string.Empty;
    public string CodigoHash { get; set; } = string.Empty;
    public string? NovoEmail { get; set; }
    public short Tentativas { get; set; }
    public DateTime CriadoEm { get; set; }
    public DateTime ExpiraEm { get; set; }
    public DateTime? UsadoEm { get; set; }
}