using Microsoft.AspNetCore.Mvc;

namespace KortexHub.Api.Configuracao;

/// <summary>Erros de validação no mesmo formato das outras respostas de erro: { mensagem, erros }.</summary>
public static class RespostaValidacao
{
    public static IActionResult Criar(ActionContext contexto)
    {
        var erros = contexto.ModelState
            .Where(campo => campo.Value?.Errors.Count > 0)
            .ToDictionary(
                campo => campo.Key,
                campo => campo.Value!.Errors
                    .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? "Valor inválido." : e.ErrorMessage)
                    .ToArray());

        return new BadRequestObjectResult(new { mensagem = "Dados inválidos.", erros });
    }
}
