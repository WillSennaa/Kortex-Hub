using System.Security.Claims;
using KortexHub.Domain.Exceptions;
using KortexHub.Infrastructure.Configuracao;
using Microsoft.AspNetCore.Mvc;

namespace KortexHub.Api.Controllers;

[ApiController]
[Produces("application/json")]
public abstract class ApiControllerBase : ControllerBase
{
    /// <summary>Papel de ADM no JWT (tipo_usuario = 'ADMIN').</summary>
    public const string PerfilAdmin = "ADMIN";

    /// <summary>Id do usuário autenticado, lido do claim "sub" do JWT.</summary>
    protected Guid UsuarioId =>
        Guid.TryParse(User.FindFirstValue(JwtConfiguracao.ClaimId), out var id)
            ? id
            : throw new NaoAutorizadoException("Sessão inválida.");
}
