namespace KortexHub.Application.DTOs.Conta;

public record AlterarEmailRequest(
    Guid UsuarioId,
    string Codigo,
    string NovoEmail
);