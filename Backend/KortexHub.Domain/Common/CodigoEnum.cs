using System.Collections.Concurrent;
using System.Text;

namespace KortexHub.Domain.Common;

/// <summary>
/// Converte enums para o texto gravado no banco e usado na API (MAIÚSCULAS_COM_SUBLINHADO)
/// e de volta. Ex.: <c>TipoCodigoVerificacao.TrocarEmail</c> ⇄ <c>"TROCAR_EMAIL"</c>.
/// </summary>
public static class CodigoEnum
{
    private static readonly ConcurrentDictionary<Type, IReadOnlyDictionary<string, object>> Cache = new();

    public static string ParaCodigo<TEnum>(this TEnum valor) where TEnum : struct, Enum
    {
        var nome = valor.ToString();
        var sb = new StringBuilder(nome.Length + 4);

        for (var i = 0; i < nome.Length; i++)
        {
            if (i > 0 && char.IsUpper(nome[i]))
            {
                sb.Append('_');
            }

            sb.Append(char.ToUpperInvariant(nome[i]));
        }

        return sb.ToString();
    }

    public static TEnum DeCodigo<TEnum>(string codigo) where TEnum : struct, Enum
    {
        return TentarConverter<TEnum>(codigo, out var valor)
            ? valor
            : throw new InvalidOperationException($"Valor '{codigo}' desconhecido para {typeof(TEnum).Name}.");
    }

    public static bool TentarConverter<TEnum>(string? codigo, out TEnum valor) where TEnum : struct, Enum
    {
        valor = default;
        if (string.IsNullOrWhiteSpace(codigo))
        {
            return false;
        }

        var mapa = Cache.GetOrAdd(typeof(TEnum), _ =>
            Enum.GetValues<TEnum>().ToDictionary(v => v.ParaCodigo(), v => (object)v, StringComparer.OrdinalIgnoreCase));

        if (mapa.TryGetValue(codigo.Trim(), out var encontrado))
        {
            valor = (TEnum)encontrado;
            return true;
        }

        return false;
    }

    /// <summary>Lista os códigos aceitos, para mensagens de erro.</summary>
    public static string CodigosAceitos<TEnum>() where TEnum : struct, Enum
        => string.Join(", ", Enum.GetValues<TEnum>().Select(v => v.ParaCodigo()));
}
