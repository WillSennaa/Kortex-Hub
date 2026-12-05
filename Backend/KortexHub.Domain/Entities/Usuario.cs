namespace KortexHub.Domain.Entities;

public class Usuario
{
    public Guid Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Sobrenome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public DateTime? EmailVerificadoEm { get; set; }
    public string Status { get; set; } = "ATIVO";
    public string TipoUsuario { get; set; } = "COMUM";
    public string? NivelPermissao { get; set; }
    public short FalhasLogin { get; set; }
    public DateTime? BloqueadoAte { get; set; }
    public DateTime CriadoEm { get; set; }
    public DateTime AtualizadoEm { get; set; }
}