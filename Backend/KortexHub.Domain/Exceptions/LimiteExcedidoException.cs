namespace KortexHub.Domain.Exceptions;

/// <summary>Limite de uso atingido, como códigos pedidos demais (HTTP 429).</summary>
public class LimiteExcedidoException : KortexException
{
    public LimiteExcedidoException(string mensagem) : base(mensagem) { }
}
