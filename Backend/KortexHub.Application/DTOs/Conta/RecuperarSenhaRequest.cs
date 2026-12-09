namespace KortexHub.Application.DTOs.Conta;

public record RecuperarSenhaRequest(
    string Email,
    string Codigo,
    string NovaSenha
);