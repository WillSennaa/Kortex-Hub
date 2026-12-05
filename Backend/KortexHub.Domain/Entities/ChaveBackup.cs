namespace KortexHub.Domain.Entities;

public class ChaveBackup
{
    public Guid UsuarioId { get; set; }
    public byte[] ChaveCifrada { get; set; } = [];
    public short Versao { get; set; } = 1;
    public DateTime CriadoEm { get; set; }
    public DateTime AtualizadoEm { get; set; }
}