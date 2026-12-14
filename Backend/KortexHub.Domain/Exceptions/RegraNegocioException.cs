namespace KortexHub.Domain.Exceptions;

/// <summary>Pedido válido, mas proibido por uma regra de negócio (HTTP 422).</summary>
public class RegraNegocioException : KortexException
{
    public RegraNegocioException(string mensagem) : base(mensagem) { }
}
