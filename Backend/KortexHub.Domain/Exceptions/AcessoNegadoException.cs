namespace KortexHub.Domain.Exceptions;

/// <summary>Usuário autenticado sem permissão para a ação (HTTP 403).</summary>
public class AcessoNegadoException : KortexException
{
    public AcessoNegadoException(string mensagem) : base(mensagem) { }
}
