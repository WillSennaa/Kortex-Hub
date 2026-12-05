namespace KortexHub.Application.DTOs.Conta;

public record AlterarSenhaRequest(
    Guid UsuarioId,
    string Codigo,
    string NovaSenha
);