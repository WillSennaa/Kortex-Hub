namespace KortexHub.Application.Interfaces.Services;

public interface IPasswordHasher
{
    string GerarHash(string senha);
    bool Verificar(string senha, string senhaHash);

    /// <summary>true quando o hash foi gerado com parâmetros mais fracos que os atuais e deve ser refeito no próximo login.</summary>
    bool PrecisaRehash(string senhaHash);

    /// <summary>
    /// Gasta o mesmo tempo de uma verificação real. Usado quando o e-mail não existe,
    /// para que o tempo de resposta não revele quais contas existem (RN35).
    /// </summary>
    void SimularVerificacao(string senha);
}
