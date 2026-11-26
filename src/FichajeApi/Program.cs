using System.Text.Json.Serialization;
using FichajeApi.Data;
using FichajeApi.Options;
using FichajeApi.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controllers + enums como texto ("Entrada"/"Salida") en el JSON
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Base de datos (SQLite en un archivo local)
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// Configuración tipada con IOptions
builder.Services.Configure<FichajeOptions>(builder.Configuration.GetSection(FichajeOptions.Seccion));

// Inyección de dependencias
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IEmpleadoService, EmpleadoService>();
builder.Services.AddScoped<IFichajeService, FichajeService>();

var app = builder.Build();

// Crea la base si no existe (para un proyecto real, usar migraciones)
using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Panel web simple (wwwroot/index.html)
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();

// Ejemplo de Minimal API
app.MapGet("/health", () => Results.Ok(new { estado = "ok" }));

app.Run();

// Permite referenciar Program desde pruebas de integración
public partial class Program { }
