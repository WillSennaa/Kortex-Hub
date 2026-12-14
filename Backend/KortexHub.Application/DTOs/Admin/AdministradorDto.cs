using KortexHub.Domain.Entities;

namespace KortexHub.Application.DTOs.Admin;

public record AdministradorDto(
    Guid Id,
    string Nome,
    string Sobrenome,
    string Email,
    string? NivelPermissao,
    bool Ativo
)
{
    public static AdministradorDto De(Usuario usuario) => new(
        usuario.Id,
        usuario.Nome,
        usuario.Sobrenome,
        usuario.Email,
        usuario.NivelPermissao,
        usuario.EstaAtivo);
}
