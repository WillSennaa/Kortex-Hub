namespace KortexHub.Domain.Exceptions;

/// <summary>Recurso inexistente (HTTP 404).</summary>
public class NaoEncontradoException : KortexException
{
    public NaoEncontradoException(string mensagem) : base(mensagem) { }
}
