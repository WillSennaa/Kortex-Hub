namespace KortexHub.Application.DTOs.Conta;

public record ExcluirContaRequest(
    Guid UsuarioId,
    string Codigo,
    string SenhaAtual
);