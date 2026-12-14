using System.ComponentModel.DataAnnotations;
using KortexHub.Application.Validation;

namespace KortexHub.Application.DTOs.Conta;

/// <summary>Pedido de código feito por um usuário logado.</summary>
/// <param name="Finalidade">CONFIRMAR_EMAIL, TROCAR_EMAIL, TROCAR_SENHA ou EXCLUIR_CONTA.</param>
/// <param name="NovoEmail">Só para TROCAR_EMAIL: o código vai para este endereço, que assim é verificado.</param>
public record SolicitarCodigoRequest(
    [Required] string Finalidade,
    [EmailAddress, StringLength(FormatosValidacao.TamanhoMaxEmail)] string? NovoEmail = null
);
