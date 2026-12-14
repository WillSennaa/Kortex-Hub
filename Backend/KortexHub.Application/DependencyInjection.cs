using KortexHub.Application.Services;
using KortexHub.Application.UseCases.Admin;
using KortexHub.Application.UseCases.Auth;
using KortexHub.Application.UseCases.Backup;
using KortexHub.Application.UseCases.Comunicacao;
using KortexHub.Application.UseCases.Conta;
using Microsoft.Extensions.DependencyInjection;

namespace KortexHub.Application;

public static class DependencyInjection
{
    /// <summary>
    /// Serviços e use cases da camada Application. Todo use case novo entra aqui; o teste
    /// InjecaoDependenciaTests falha se algum controller pedir algo não registrado.
    /// As implementações das interfaces (repositórios, e-mail, transação) vêm do AddInfrastructure.
    /// </summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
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
        services.AddScoped<ObterContaUseCase>();
        services.AddScoped<AlterarNomeUseCase>();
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
