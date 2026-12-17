using MicroserviceSongV5.Data;
using MicroserviceSongV5.Endpoints;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// 1. Inyección de dependencias: DbContext de EF Core apuntando a SQL Server.
//    AddDbContext lo registra con ciclo de vida Scoped (uno por petición HTTP),
//    que es el comportamiento recomendado para DbContext.
// ---------------------------------------------------------------------------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión 'DefaultConnection' en appsettings.json.");

builder.Services.AddDbContext<PoliMusicSongDbContext>(options =>
    options.UseSqlServer(connectionString));

// ---------------------------------------------------------------------------
// 2. Swagger / OpenAPI: explora los endpoints Minimal API y genera la
//    documentación interactiva que se publica en /swagger.
// ---------------------------------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MicroserviceSongV5 API",
        Version = "v1",
        Description = "Microservicio REST desarrollado con Minimal APIs y Entity Framework Core " +
                      "para administrar las canciones de la base de datos BDD_PoliMusic_Song."
    });
});

var app = builder.Build();

// ---------------------------------------------------------------------------
// 3. Middleware de Swagger: interfaz gráfica en /swagger y documento JSON en
//    /swagger/v1/swagger.json. Se habilita siempre para facilitar las pruebas.
// ---------------------------------------------------------------------------
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "MicroserviceSongV5 API v1");
    options.DocumentTitle = "MicroserviceSongV5 - Swagger UI";
    options.RoutePrefix = "swagger";
});

// ---------------------------------------------------------------------------
// 4. Endpoints CRUD (Minimal APIs) definidos en Endpoints/SongEndpoints.cs.
// ---------------------------------------------------------------------------
app.MapSongEndpoints();

app.Run();
