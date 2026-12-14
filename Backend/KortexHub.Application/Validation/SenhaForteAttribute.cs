using System.ComponentModel.DataAnnotations;

namespace KortexHub.Application.Validation;

/// <summary>Política de senha: 8 a 128 caracteres, com pelo menos uma letra e um número.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter | AttributeTargets.Field)]
public sealed class SenhaForteAttribute : ValidationAttribute
{
    public const int TamanhoMinimo = 8;
    public const int TamanhoMaximo = 128;

    public SenhaForteAttribute()
        : base($"A senha deve ter de {TamanhoMinimo} a {TamanhoMaximo} caracteres, com pelo menos uma letra e um número.")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is not string senha)
        {
            return false;
        }

        return senha.Length is >= TamanhoMinimo and <= TamanhoMaximo
            && senha.Any(char.IsLetter)
            && senha.Any(char.IsDigit);
    }
}
