using System.ComponentModel.DataAnnotations;
using KortexHub.Application.DTOs.Auth;
using KortexHub.Application.DTOs.Conta;
using KortexHub.Application.Validation;

namespace KortexHub.Tests.Application;

public class ValidacaoTests
{
    [Theory]
    [InlineData("SenhaForte123", true)]
    [InlineData("abc12345", true)]
    [InlineData("curta1", false)]          // menos de 8
    [InlineData("somenteletras", false)]   // sem número
    [InlineData("1234567890", false)]      // sem letra
    [InlineData("", false)]
    public void SenhaForte(string senha, bool valida)
    {
        Assert.Equal(valida, new SenhaForteAttribute().IsValid(senha));
    }

    [Fact]
    public void Cadastro_ComEmailInvalidoENomeLongo_TemErros()
    {
        var request = new RegistrarUsuarioRequest(new string('a', 101), "Teste", "nao-e-email", "SenhaForte123");

        var erros = Validar(request);

        Assert.Contains(erros, e => e.MemberNames.Contains(nameof(RegistrarUsuarioRequest.Nome)));
        Assert.Contains(erros, e => e.MemberNames.Contains(nameof(RegistrarUsuarioRequest.Email)));
    }

    [Theory]
    [InlineData("123456", true)]
    [InlineData("12345", false)]
    [InlineData("12345a", false)]
    public void Codigo_TemQueTerSeisDigitos(string codigo, bool valido)
    {
        var erros = Validar(new ConfirmarEmailRequest(codigo));

        Assert.Equal(valido, erros.Count == 0);
    }

    /// <summary>
    /// Valida os atributos dos parâmetros do construtor, como o ASP.NET Core faz com records.
    /// </summary>
    private static List<ValidationResult> Validar(object request)
    {
        var erros = new List<ValidationResult>();
        var construtor = request.GetType().GetConstructors().Single(c => c.GetParameters().Length > 0);

        foreach (var parametro in construtor.GetParameters())
        {
            var valor = request.GetType().GetProperty(parametro.Name!)!.GetValue(request);
            var contexto = new ValidationContext(request) { MemberName = parametro.Name };
            var atributos = parametro.GetCustomAttributes(typeof(ValidationAttribute), true).Cast<ValidationAttribute>();
            Validator.TryValidateValue(valor!, contexto, erros, atributos);
        }

        return erros;
    }
}
