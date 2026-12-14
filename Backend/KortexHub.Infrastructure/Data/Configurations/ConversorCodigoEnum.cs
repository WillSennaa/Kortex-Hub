using KortexHub.Domain.Common;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace KortexHub.Infrastructure.Data.Configurations;

/// <summary>Grava enums como o texto dos CHECKs do banco (ex.: TrocarEmail ⇄ 'TROCAR_EMAIL').</summary>
public class ConversorCodigoEnum<TEnum> : ValueConverter<TEnum, string>
    where TEnum : struct, Enum
{
    public ConversorCodigoEnum()
        : base(valor => valor.ParaCodigo(), texto => CodigoEnum.DeCodigo<TEnum>(texto))
    {
    }
}
