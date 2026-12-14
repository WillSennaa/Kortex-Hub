using KortexHub.Application.Interfaces.Services;
using KortexHub.Domain.Interfaces.Repositories;
using KortexHub.Infrastructure.Configuracao;
using KortexHub.Infrastructure.Data;
using KortexHub.Infrastructure.Repositories;
using KortexHub.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace KortexHub.Infrastructure;

public static class DependencyInjection
{
    /// <param name="exibirCodigosNoLog">true só em desenvolvimento: o EmailSender simulado escreve o código no log.</param>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        bool exibirCodigosNoLog = false)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection não foi configurada.");

        services.AddDbContext<KortexDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Segredos lidos e validados na subida: se faltar algum, a API nem inicia.
        services.AddSingleton(JwtConfiguracao.Carregar(configuration));
        services.AddSingleton<ITokenHasher>(TokenHasher.DaConfiguracao(configuration));
        services.AddSingleton<IChaveBackupProtector>(ChaveBackupProtector.DaConfiguracao(configuration));

        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton<IPasswordHasher>(new PasswordHasher());
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IEmailSender>(sp =>
            new EmailSender(sp.GetRequiredService<ILogger<EmailSender>>(), exibirCodigosNoLog));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Repositórios
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<ICodigoVerificacaoRepository, CodigoVerificacaoRepository>();
        services.AddScoped<IChaveBackupRepository, ChaveBackupRepository>();
        services.AddScoped<IFeedbackRepository, FeedbackRepository>();
        services.AddScoped<INotificacaoSistemaRepository, NotificacaoSistemaRepository>();

        return services;
    }
}
