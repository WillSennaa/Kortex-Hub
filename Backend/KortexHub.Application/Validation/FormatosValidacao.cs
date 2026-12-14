namespace KortexHub.Application.Validation;

public static class FormatosValidacao
{
    /// <summary>Código de verificação: exatamente 6 dígitos (RN05).</summary>
    public const string Codigo = @"^\d{6}$";
    public const string MensagemCodigo = "O código deve ter 6 dígitos.";

    public const int TamanhoMaxEmail = 150;
    public const int TamanhoMaxNome = 100;
    public const int TamanhoMaxTexto = 2000;
}
