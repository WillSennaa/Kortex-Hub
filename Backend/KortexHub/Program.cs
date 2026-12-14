using KortexHub.Api.Configuracao;
using KortexHub.Api.Middleware;
using KortexHub.Application;
using KortexHub.Infrastructure;
using KortexHub.Infrastructure.Configuracao;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .ConfigureApiBehaviorOptions(options =>
        options.InvalidModelStateResponseFactory = RespostaValidacao.Criar);

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Cole o accessToken JWT retornado no login."
        };

        document.Security ??= [];
        document.Security.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });

        return Task.CompletedTask;
    });
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
// Exigido pelo app.UseExceptionHandler() sem parâmetros. As respostas de erro continuam
// no formato { "mensagem" } do GlobalExceptionHandler.
builder.Services.AddProblemDetails();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration, exibirCodigosNoLog: builder.Environment.IsDevelopment());

var jwtConfiguracao = JwtConfiguracao.Carregar(builder.Configuration);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Mantém os nomes curtos ("sub", "role") que a API emite e o app lê.
        options.MapInboundClaims = false;
        options.TokenValidationParameters = jwtConfiguracao.ParametrosValidacao();

        // Sem estes eventos, o 401 (sem token ou token vencido) e o 403 (perfil COMUM numa rota de ADM)
        // saem com o corpo vazio. Assim seguem o mesmo formato do resto da API: { "mensagem": "..." }.
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async contexto =>
            {
                contexto.HandleResponse();
                if (contexto.Response.HasStarted)
                {
                    return;
                }

                contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
                contexto.Response.Headers.WWWAuthenticate = "Bearer";
                await contexto.Response.WriteAsJsonAsync(
                    new { mensagem = "Sessão inválida ou expirada. Entre novamente." });
            },
            OnForbidden = async contexto =>
            {
                contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
                await contexto.Response.WriteAsJsonAsync(
                    new { mensagem = "Você não tem permissão para acessar este recurso." });
            }
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddLimitesDeRequisicao(builder.Configuration);

// Atrás de um proxy (Render, Railway, Fly etc.) o IP real chega em X-Forwarded-For.
// Só ligue onde a API NÃO fica exposta direto: senão qualquer um forja o cabeçalho e escapa do limite por IP.
var confiarEmProxy = builder.Configuration.GetValue<bool>("Proxy:ConfiarEmCabecalhosEncaminhados");
if (confiarEmProxy)
{
    builder.Services.Configure<ForwardedHeadersOptions>(options =>
    {
        options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
        options.KnownIPNetworks.Clear();
        options.KnownProxies.Clear();
    });
}

var app = builder.Build();

if (confiarEmProxy)
{
    app.UseForwardedHeaders();
}

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "KortexHub.Api v1");
    });
}

app.UseHttpsRedirection();

app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
