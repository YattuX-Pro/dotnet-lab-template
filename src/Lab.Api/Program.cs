using Lab.Api.Endpoints;
using Lab.Api.Errors;
using Lab.Application;
using Lab.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<DomainExceptionHandler>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    await app.Services.EnsureDatabaseCreatedAsync();
}

app.MapHealthChecks("/health");
app.MapItemEndpoints();

await app.RunAsync();

// Rend Program visible pour WebApplicationFactory dans les tests d'intégration.
public partial class Program;
