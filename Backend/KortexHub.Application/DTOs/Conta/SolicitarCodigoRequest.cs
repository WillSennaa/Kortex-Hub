namespace KortexHub.Application.DTOs.Conta;

public record SolicitarCodigoRequest(
    string Email,
    string Finalidade,
    string? NovoEmail = null
);