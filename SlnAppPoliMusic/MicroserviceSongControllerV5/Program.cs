using System.Reflection;
using System.Text.Json;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Middleware;
using MicroserviceSongControllerV5.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// 1. Cadena de conexión a SQL Server.
//    Se lee de appsettings.json (ConnectionStrings:DefaultConnection) y se
//    valida al arrancar para fallar con un mensaje claro si falta.
// ---------------------------------------------------------------------------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "No se encontró la cadena de conexión 'DefaultConnection' en appsettings.json.");

// ---------------------------------------------------------------------------
// 2. DbContext de Entity Framework Core con el proveedor de SQL Server.
//    AddDbContext registra el contexto con ciclo de vida Scoped (una instancia
//    por solicitud HTTP), que es el ciclo recomendado para DbContext.
// ---------------------------------------------------------------------------
builder.Services.AddDbContext<PoliMusicSongDbContext>(options =>
    options.UseSqlServer(connectionString));

// ---------------------------------------------------------------------------
// 3. Servicios de negocio: interfaz -> implementación concreta, ambos Scoped.
//    El controlador recibe ISongService por inyección de dependencias.
// ---------------------------------------------------------------------------
builder.Services.AddScoped<ISongService, SongService>();

// ---------------------------------------------------------------------------
// 4. Controladores (ASP.NET Core Web API basada en Controllers, sin Minimal APIs).
// ---------------------------------------------------------------------------
builder.Services.AddControllers();

// Personaliza las respuestas 400 que genera automáticamente [ApiController]:
// título en español, claves en camelCase y contenido application/problem+json.
builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState
            .Where(entry => entry.Value is not null && entry.Value.Errors.Count > 0)
            .SelectMany(entry => entry.Value!.Errors.Select(error => new
            {
                Key = JsonNamingPolicy.CamelCase.ConvertName(entry.Key),
                Message = string.IsNullOrWhiteSpace(error.ErrorMessage)
                    ? "El valor enviado no es válido."
                    : error.ErrorMessage
            }))
            .GroupBy(error => error.Key, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => group.Select(error => error.Message).Distinct().ToArray());

        var problem = new ValidationProblemDetails(errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Datos inválidos",
            Detail = "Se encontraron errores de validación en la solicitud.",
            Instance = context.HttpContext.Request.Path
        };
        problem.Extensions["traceId"] = context.HttpContext.TraceIdentifier;

        return new BadRequestObjectResult(problem)
        {
            ContentTypes = { "application/problem+json" }
        };
    };
});

// ---------------------------------------------------------------------------
// 5. Swagger / OpenAPI: documenta los controladores y publica la interfaz
//    interactiva en /swagger. Se incluyen los comentarios XML del código.
// ---------------------------------------------------------------------------
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "MicroserviceSongControllerV5 API",
        Version = "v1",
        Description = "Microservicio REST desarrollado con ASP.NET Core Web API (controladores) y " +
                      "Entity Framework Core para administrar las canciones de la base de datos " +
                      "BDD_PoliMusic_Song."
    });

    // Carga el archivo XML generado por el compilador para mostrar las descripciones
    // de clases, métodos y respuestas en Swagger UI.
    var xmlFileName = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFileName);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
    }
});

var app = builder.Build();

// ---------------------------------------------------------------------------
// 6. Middleware global de errores: debe ir primero para capturar cualquier
//    excepción producida por los componentes posteriores.
// ---------------------------------------------------------------------------
app.UseMiddleware<ExceptionHandlingMiddleware>();

// ---------------------------------------------------------------------------
// 7. Swagger habilitado en todos los entornos para facilitar pruebas y
//    sustentación. En producción puede condicionarse a IsDevelopment().
// ---------------------------------------------------------------------------
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "MicroserviceSongControllerV5 API v1");
    options.DocumentTitle = "MicroserviceSongControllerV5 - Swagger UI";
    options.RoutePrefix = "swagger";
});

// ---------------------------------------------------------------------------
// 8. Mapeo de los controladores atribuidos ([ApiController] + [Route]).
// ---------------------------------------------------------------------------
app.MapControllers();

app.Run();
