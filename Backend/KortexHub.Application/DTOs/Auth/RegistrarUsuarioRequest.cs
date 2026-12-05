namespace KortexHub.Application.DTOs.Auth;

public record RegistrarUsuarioRequest(
    string Nome,
    string Sobrenome,
    string Email,
    string Senha
);