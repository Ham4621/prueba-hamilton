using Backend;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using DotNetEnv;

// Cargar variables de entorno desde .env
Env.Load();

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// HttpClient para OpenRouter
builder.Services.AddHttpClient<Backend.Interfaces.IOpenRouterService, Backend.Services.OpenRouterService>();

// Servicios
builder.Services.AddScoped<Backend.Services.IAnalisisService, Backend.Services.AnalisisService>();

// Database Context - Usar SQL Server o fallback InMemory
var databaseProvider = Environment.GetEnvironmentVariable("DB_PROVIDER")
    ?? builder.Configuration.GetValue<string>("DatabaseProvider")
    ?? "InMemory";

if (string.Equals(databaseProvider, "SqlServer", StringComparison.OrdinalIgnoreCase))
{
    var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
        ?? builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Server=localhost;Database=AnalisisRequerimientos;Trusted_Connection=True;TrustServerCertificate=True;";

    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionString));
}
else if (string.Equals(databaseProvider, "InMemory", StringComparison.OrdinalIgnoreCase))
{
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseInMemoryDatabase("AnalisisRequerimientos"));
}
else
{
    throw new InvalidOperationException($"Proveedor de base de datos no soportado: {databaseProvider}. Usa 'SqlServer' o 'InMemory'.");
}

// Configurar OpenRouter API Key: .env tiene prioridad sobre appsettings.json
// Si está en .env, sobreescribe appsettings.json para mayor seguridad
var apiKeyFromEnv = Environment.GetEnvironmentVariable("OPENROUTER_API_KEY");
if (!string.IsNullOrEmpty(apiKeyFromEnv))
{
    builder.Configuration["OpenRouter:ApiKey"] = apiKeyFromEnv;
}

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();
