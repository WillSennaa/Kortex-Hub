namespace KortexHub.Domain.Exceptions;

/// <summary>
/// Base das exceções esperadas do sistema. Só elas viram respostas HTTP com
/// mensagem para o cliente; qualquer outra exceção vira 500 com mensagem genérica.
/// </summary>
public abstract class KortexException : Exception
{
    protected KortexException(string mensagem) : base(mensagem) { }
}
