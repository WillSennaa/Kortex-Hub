namespace KortexHub.Domain.Exceptions;

/// <summary>Credenciais ou sessão inválidas (HTTP 401).</summary>
public class NaoAutorizadoException : KortexException
{
    public NaoAutorizadoException(string mensagem) : base(mensagem) { }
}
