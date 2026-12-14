using KortexHub.Domain.Common;
using KortexHub.Domain.Entities;

namespace KortexHub.Application.DTOs.Auth;

public record UsuarioDto(
    Guid Id,
    string Nome,
    string Sobrenome,
    string Email,
    bool EmailVerificado,
    string Status,
    string TipoUsuario
)
{
    public static UsuarioDto De(Usuario usuario) => new(
        usuario.Id,
        usuario.Nome,
        usuario.Sobrenome,
        usuario.Email,
        usuario.EmailVerificado,
        usuario.Status.ParaCodigo(),
        usuario.TipoUsuario.ParaCodigo());
}
