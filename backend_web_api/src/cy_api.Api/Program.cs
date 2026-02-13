using cy_api.Api.Extensions;
using cy_api.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Service registrations
builder.Services.AddArcadeServices(builder.Configuration);

var app = builder.Build();

// Data initialization
await app.InitializeDataAsync();

await DbSeeder.SeedDbAsync(app.Services);

// Middleware + endpoints
app.UseArcadePipeline();

app.Run();