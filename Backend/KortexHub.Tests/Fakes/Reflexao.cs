namespace KortexHub.Tests.Fakes;

/// <summary>
/// As entidades só mudam pelos próprios métodos (setters privados). Os repositórios reais
/// fazem algumas mudanças direto no banco, de forma atômica (UPDATE ... WHERE); os falsos
/// imitam isso escrevendo na propriedade por reflexão.
/// </summary>
public static class Reflexao
{
    public static void Definir<T>(object entidade, string propriedade, T valor)
    {
        var info = entidade.GetType().GetProperty(propriedade)
            ?? throw new InvalidOperationException($"Propriedade {propriedade} não existe.");
        info.SetValue(entidade, valor);
    }
}
