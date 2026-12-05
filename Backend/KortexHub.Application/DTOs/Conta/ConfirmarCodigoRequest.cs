namespace KortexHub.Application.DTOs.Conta;

public record ConfirmarCodigoRequest(
    Guid UsuarioId,
    string Tipo,
    string Codigo
);