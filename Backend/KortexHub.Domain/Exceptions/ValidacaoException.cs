namespace KortexHub.Domain.Exceptions;

/// <summary>Dados de entrada inválidos (HTTP 400).</summary>
public class ValidacaoException : KortexException
{
    public ValidacaoException(string mensagem) : base(mensagem) { }
}
