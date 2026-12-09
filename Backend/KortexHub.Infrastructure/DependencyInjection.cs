using KortexHub.Application.Interfaces.Services;
using KortexHub.Application.UseCases.Auth;
using KortexHub.Application.UseCases.Backup;
using KortexHub.Application.UseCases.Comunicacao;
using KortexHub.Application.UseCases.Conta;
using KortexHub.Domain.Interfaces.Repositories;
using KortexHub.Infrastructure.Data;
using KortexHub.Infrastructure.Repositories;
using KortexHub.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KortexHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection não foi configurada.");

        services.AddDbContext<KortexDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Repositórios
        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<ICodigoVerificacaoRepository, CodigoVerificacaoRepository>();
        services.AddScoped<IChaveBackupRepository, ChaveBackupRepository>();
        services.AddScoped<IFeedbackRepository, FeedbackRepository>();
        services.AddScoped<INotificacaoSistemaRepository, NotificacaoSistemaRepository>();

        // Serviços
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IEmailSender, EmailSender>();

        // UseCases - Auth
        services.AddScoped<RegistrarUsuarioUseCase>();
        services.AddScoped<LoginUseCase>();
        services.AddScoped<RefreshTokenUseCase>();
        services.AddScoped<LogoutUseCase>();

        // UseCases - Conta
        services.AddScoped<SolicitarCodigoVerificacaoUseCase>();
        services.AddScoped<AlterarSenhaUseCase>();
        services.AddScoped<AlterarEmailUseCase>();
        services.AddScoped<RecuperarSenhaUseCase>();
        services.AddScoped<ExcluirContaUseCase>();

        // UseCases - Backup
        services.AddScoped<ObterBackupMetadadosUseCase>();
        services.AddScoped<RegistrarBackupMetadadosUseCase>();

        // UseCases - Comunicação
        services.AddScoped<CriarFeedbackUseCase>();
        services.AddScoped<ListarNotificacoesAtivasUseCase>();

        return services;
    }
}