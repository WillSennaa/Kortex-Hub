using KortexHub.Application.Interfaces.Services;
using KortexHub.Application.Services;
using KortexHub.Application.UseCases.Admin;
using KortexHub.Application.UseCases.Auth;
using KortexHub.Application.UseCases.Backup;
using KortexHub.Application.UseCases.Comunicacao;
using KortexHub.Application.UseCases.Conta;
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

        // Repositórios
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<ICodigoVerificacaoRepository, CodigoVerificacaoRepository>();
        services.AddScoped<IChaveBackupRepository, ChaveBackupRepository>();
        services.AddScoped<IFeedbackRepository, FeedbackRepository>();
        services.AddScoped<INotificacaoSistemaRepository, NotificacaoSistemaRepository>();

        services.AddApplication();
        return services;
    }

    /// <summary>
    /// Serviços e use cases da camada Application. Todo use case novo entra aqui; o teste
    /// InjecaoDependenciaTests falha se algum controller pedir algo não registrado.
    /// </summary>
    private static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Serviços compartilhados
        services.AddScoped<EmissorSessao>();
        services.AddScoped<VerificadorCodigo>();
        services.AddScoped<VerificadorAdmin>();

        // UseCases - Auth
        services.AddScoped<RegistrarUsuarioUseCase>();
        services.AddScoped<LoginUseCase>();
        services.AddScoped<RefreshTokenUseCase>();
        services.AddScoped<LogoutUseCase>();

        // UseCases - Conta
        services.AddScoped<SolicitarCodigoVerificacaoUseCase>();
        services.AddScoped<ConfirmarEmailUseCase>();
        services.AddScoped<AlterarSenhaUseCase>();
        services.AddScoped<AlterarEmailUseCase>();
        services.AddScoped<RecuperarSenhaUseCase>();
        services.AddScoped<DesativarContaUseCase>();
        services.AddScoped<ExcluirContaUseCase>();

        // UseCases - Backup
        services.AddScoped<AtivarBackupUseCase>();
        services.AddScoped<ObterChaveBackupUseCase>();

        // UseCases - Comunicação
        services.AddScoped<CriarFeedbackUseCase>();
        services.AddScoped<ListarMeusFeedbacksUseCase>();
        services.AddScoped<ListarNotificacoesAtivasUseCase>();
        services.AddScoped<ListarFeedbacksUseCase>();
        services.AddScoped<ResponderFeedbackUseCase>();
        services.AddScoped<CriarNotificacaoUseCase>();
        services.AddScoped<EncerrarNotificacaoUseCase>();

        // UseCases - Admin
        services.AddScoped<ListarAdministradoresUseCase>();
        services.AddScoped<PromoverAdminUseCase>();
        services.AddScoped<RemoverAdminUseCase>();

        return services;
    }
}
