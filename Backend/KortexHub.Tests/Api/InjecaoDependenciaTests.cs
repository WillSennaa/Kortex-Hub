using System.Reflection;
using KortexHub.Api.Controllers;
using KortexHub.Application;
using KortexHub.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KortexHub.Tests.Api;

/// <summary>
/// Regressão do bug em que o ComunicacaoController pedia use cases não registrados e
/// todas as rotas dele quebravam. Monta cada controller como o ASP.NET Core faria.
/// Não conecta no banco: o DbContext só abre conexão na primeira consulta.
/// </summary>
public class InjecaoDependenciaTests
{
    public static IEnumerable<object[]> Controllers() =>
        typeof(ApiControllerBase).Assembly.GetTypes()
            .Where(t => typeof(ControllerBase).IsAssignableFrom(t) && !t.IsAbstract)
            .Select(t => new object[] { t.Name });

    [Theory]
    [MemberData(nameof(Controllers))]
    public void TodoController_ConsegueSerCriadoPelaInjecaoDeDependencias(string nomeController)
    {
        var tipo = typeof(ApiControllerBase).Assembly.GetTypes().Single(t => t.Name == nomeController);
        using var provider = CriarServicos();
        using var escopo = provider.CreateScope();

        var controller = ActivatorUtilities.CreateInstance(escopo.ServiceProvider, tipo);

        Assert.NotNull(controller);
    }

    [Fact]
    public void ApiSemSegredos_NaoSobe()
    {
        var configuracao = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Host=localhost;Database=teste"
            })
            .Build();

        Assert.Throws<InvalidOperationException>(() => new ServiceCollection().AddInfrastructure(configuracao));
    }

    private static ServiceProvider CriarServicos()
    {
        var configuracao = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = "Host=localhost;Database=teste;Username=teste;Password=teste",
                ["Jwt:SecretKey"] = "chave-jwt-de-teste-com-mais-de-32-bytes!!",
                ["Seguranca:SegredoCodigos"] = "segredo-de-teste-com-mais-de-32-bytes!!",
                ["Backup:VersaoChaveMestra"] = "1",
                ["Backup:ChavesMestras:1"] = Convert.ToBase64String(new byte[32])
            })
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton<IConfiguration>(configuracao);
        services.AddApplication();
        services.AddInfrastructure(configuracao);

        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
    }
}
