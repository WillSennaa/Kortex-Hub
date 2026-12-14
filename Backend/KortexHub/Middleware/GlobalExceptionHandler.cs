using KortexHub.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace KortexHub.Api.Middleware;

/// <summary>
/// Só exceções do próprio sistema (KortexException) mostram a mensagem ao cliente.
/// Exceções do .NET, do EF ou do banco viram 500 com mensagem genérica, sem vazar detalhes internos.
/// </summary>
public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (statusCode, mensagem) = exception switch
        {
            ValidacaoException ex => (StatusCodes.Status400BadRequest, ex.Message),
            NaoAutorizadoException ex => (StatusCodes.Status401Unauthorized, ex.Message),
            AcessoNegadoException ex => (StatusCodes.Status403Forbidden, ex.Message),
            NaoEncontradoException ex => (StatusCodes.Status404NotFound, ex.Message),
            ConflitoException ex => (StatusCodes.Status409Conflict, ex.Message),
            RegraNegocioException ex => (StatusCodes.Status422UnprocessableEntity, ex.Message),
            LimiteExcedidoException ex => (StatusCodes.Status429TooManyRequests, ex.Message),

            // Dois pedidos simultâneos com o mesmo dado único (ex.: cadastro com o mesmo e-mail).
            DbUpdateException { InnerException: PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } }
                => (StatusCodes.Status409Conflict, "Este dado já está em uso."),

            BadHttpRequestException ex => (ex.StatusCode, "Requisição inválida."),

            _ => (StatusCodes.Status500InternalServerError, "Erro interno no servidor.")
        };

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception, "Erro não tratado na requisição {Path}", httpContext.Request.Path);
        }
        else
        {
            _logger.LogWarning("Requisição rejeitada com HTTP {StatusCode}: {Mensagem}", statusCode, mensagem);
        }

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(new { mensagem }, cancellationToken);

        return true;
    }
}
