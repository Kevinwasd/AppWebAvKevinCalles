using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceSongControllerV5.Middleware;

/// <summary>
/// Middleware global para el manejo centralizado de errores no controlados.
/// Evita repetir bloques <c>try/catch</c> en los controladores y devuelve
/// respuestas uniformes con el formato <see cref="ProblemDetails"/> (RFC 7807).
/// </summary>
public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    /// <summary>
    /// Inicializa el middleware con el siguiente componente de la tubería y el logger.
    /// </summary>
    /// <param name="next">Siguiente middleware en el pipeline de ASP.NET Core.</param>
    /// <param name="logger">Logger para registrar los errores.</param>
    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Ejecuta el siguiente middleware y captura cualquier excepción no controlada.
    /// </summary>
    /// <param name="context">Contexto de la solicitud HTTP actual.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            // Validación defensiva lanzada por la capa de servicios: 400 Bad Request.
            _logger.LogWarning(
                ex,
                "Solicitud con datos inválidos: {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            await WriteProblemAsync(
                context,
                StatusCodes.Status400BadRequest,
                "Datos inválidos",
                ex.Message);
        }
        catch (Exception ex)
        {
            // Error inesperado: se registra el detalle en el log, pero no se expone al cliente.
            _logger.LogError(
                ex,
                "Error no controlado al procesar {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            await WriteProblemAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Error interno del servidor",
                "Ocurrió un error inesperado al procesar la solicitud. Intente nuevamente más tarde.");
        }
    }

    /// <summary>
    /// Escribe una respuesta HTTP con el formato <c>application/problem+json</c>.
    /// </summary>
    /// <param name="context">Contexto HTTP de la solicitud.</param>
    /// <param name="statusCode">Código de estado HTTP a devolver.</param>
    /// <param name="title">Título corto y legible del problema.</param>
    /// <param name="detail">Descripción específica del problema.</param>
    private static async Task WriteProblemAsync(
        HttpContext context,
        int statusCode,
        string title,
        string detail)
    {
        // Si la respuesta ya comenzó a enviarse no es posible modificarla.
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        // Identificador útil para correlacionar la respuesta con el log del servidor.
        problem.Extensions["traceId"] = context.TraceIdentifier;

        await context.Response.WriteAsJsonAsync(problem, cancellationToken: context.RequestAborted);
    }
}
