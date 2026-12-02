using System.Globalization;
using Microsoft.Extensions.Options;
using RastreioHub.Application;
using RastreioHub.Application.Abstracoes;
using RastreioHub.Application.Rastreamento;
using RastreioHub.Infrastructure;
using RastreioHub.Web.Components;
using RastreioHub.Web.Servicos;
using RastreioHub.Web.Ui;
using RastreioHub.Web.Workers;

// O app é todo em português do Brasil: datas ("quarta-feira, 21 de junho") e números.
var culturaBrasil = CultureInfo.GetCultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentCulture = culturaBrasil;
CultureInfo.DefaultThreadCurrentUICulture = culturaBrasil;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Camadas
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Usuário fixo de desenvolvimento (fase 1). Scoped = um por circuito, como será com o Identity.
builder.Services.Configure<UsuarioDesenvolvimentoOptions>(builder.Configuration.GetSection(UsuarioDesenvolvimentoOptions.Secao));
builder.Services.AddScoped<UsuarioDesenvolvimento>();
builder.Services.AddScoped<IUsuarioAtual>(sp => sp.GetRequiredService<UsuarioDesenvolvimento>());
builder.Services.AddScoped<AtualizacoesDoUsuario>();

// Worker de rastreamento
builder.Services.AddOptions<RastreamentoOptions>()
    .Bind(builder.Configuration.GetSection(RastreamentoOptions.Secao))
    .ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<RastreamentoOptions>, RastreamentoOptionsValidator>();
builder.Services.AddHostedService<RastreamentoWorker>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
