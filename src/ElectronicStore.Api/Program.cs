using ElectronicStore.Api;
using ElectronicStore.Api.Observability;
using ElectronicStore.Application;
using ElectronicStore.Infrastructure;
using ElectronicStore.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);
builder.AddStructuredLogging();

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddPresentation();

var app = builder.Build();

app.ValidateSettings();
await app.Services.MigrateDatabaseAsync();
await app.InitializeChatbotAsync();

app.UsePresentation();
app.Run();

// Exposed so integration tests can host the app with WebApplicationFactory<Program>.
public partial class Program;
