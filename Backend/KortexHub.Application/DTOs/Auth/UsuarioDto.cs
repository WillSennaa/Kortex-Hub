namespace KortexHub.Application.DTOs.Auth;

public record UsuarioDto(
    Guid Id,
    string Nome,
    string Sobrenome,
    string Email,
    string Status,
    string TipoUsuario
);