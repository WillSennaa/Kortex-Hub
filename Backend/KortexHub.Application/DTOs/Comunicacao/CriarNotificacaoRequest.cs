using System.ComponentModel.DataAnnotations;
using KortexHub.Application.Validation;

namespace KortexHub.Application.DTOs.Comunicacao;

/// <param name="DataExpiracao">Opcional. Envie com fuso (ex.: 2026-12-31T23:59:00-03:00); é convertida para UTC.</param>
public record CriarNotificacaoRequest(
    [Required, StringLength(100)] string Titulo,
    [Required, StringLength(FormatosValidacao.TamanhoMaxTexto)] string Conteudo,
    DateTimeOffset? DataExpiracao
);
