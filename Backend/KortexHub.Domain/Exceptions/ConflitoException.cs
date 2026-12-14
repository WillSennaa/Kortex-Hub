namespace KortexHub.Domain.Exceptions;

/// <summary>Conflito com o estado atual, como e-mail já cadastrado (HTTP 409).</summary>
public class ConflitoException : KortexException
{
    public ConflitoException(string mensagem) : base(mensagem) { }
}
