using MicroserviceSongV5.Contracts;
using MicroserviceSongV5.Data;
using MicroserviceSongV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongV5.Endpoints;

/// <summary>
/// Define los endpoints CRUD del recurso "songs" usando Minimal APIs.
/// Se agrupan bajo la ruta /api/songs para evitar repetir la URL en cada endpoint.
/// </summary>
public static class SongEndpoints
{
    /// <summary>Registra todos los endpoints de canciones en la aplicación.</summary>
    public static IEndpointRouteBuilder MapSongEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/songs")
                       .WithTags("Songs");

        // GET /api/songs -> Lista todas las canciones.
        group.MapGet("/", GetAllSongs)
             .WithName("GetAllSongs")
             .WithSummary("Obtiene todas las canciones registradas.")
             .Produces<IEnumerable<SongResponse>>(StatusCodes.Status200OK);

        // GET /api/songs/{id} -> Consulta una canción por su ID_SONG.
        group.MapGet("/{id:int}", GetSongById)
             .WithName("GetSongById")
             .WithSummary("Obtiene una canción por su identificador.")
             .Produces<SongResponse>(StatusCodes.Status200OK)
             .ProducesProblem(StatusCodes.Status404NotFound);

        // POST /api/songs -> Registra una nueva canción.
        group.MapPost("/", CreateSong)
             .WithName("CreateSong")
             .WithSummary("Registra una nueva canción.")
             .Accepts<SongRequest>("application/json")
             .Produces<SongResponse>(StatusCodes.Status201Created)
             .ProducesValidationProblem();

        // PUT /api/songs/{id} -> Actualiza los datos de una canción existente.
        group.MapPut("/{id:int}", UpdateSong)
             .WithName("UpdateSong")
             .WithSummary("Actualiza una canción existente.")
             .Accepts<SongRequest>("application/json")
             .Produces(StatusCodes.Status204NoContent)
             .ProducesValidationProblem()
             .ProducesProblem(StatusCodes.Status404NotFound);

        // DELETE /api/songs/{id} -> Elimina una canción por su ID_SONG.
        group.MapDelete("/{id:int}", DeleteSong)
             .WithName("DeleteSong")
             .WithSummary("Elimina una canción por su identificador.")
             .Produces(StatusCodes.Status204NoContent)
             .ProducesProblem(StatusCodes.Status404NotFound);

        return app;
    }

    /// <summary>Devuelve todas las canciones ordenadas por ID_SONG.</summary>
    private static async Task<IResult> GetAllSongs(PoliMusicSongDbContext db, CancellationToken ct)
    {
        // AsNoTracking mejora el rendimiento en consultas de solo lectura.
        var songs = await db.Songs
                            .AsNoTracking()
                            .OrderBy(s => s.IdSong)
                            .Select(s => new SongResponse(s.IdSong, s.SongName, s.SongPath, s.Plays))
                            .ToListAsync(ct);

        return Results.Ok(songs);
    }

    /// <summary>Devuelve una canción según su ID o 404 si no existe.</summary>
    private static async Task<IResult> GetSongById(int id, PoliMusicSongDbContext db, CancellationToken ct)
    {
        var song = await db.Songs
                           .AsNoTracking()
                           .FirstOrDefaultAsync(s => s.IdSong == id, ct);

        return song is null
            ? SongNotFound(id)
            : Results.Ok(SongResponse.FromEntity(song));
    }

    /// <summary>Crea una canción y devuelve 201 con la ubicación del nuevo recurso.</summary>
    private static async Task<IResult> CreateSong(SongRequest request, PoliMusicSongDbContext db, CancellationToken ct)
    {
        // Validación manual de los datos de entrada (400 Bad Request si hay errores).
        var errors = request.Validate();
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        var song = new Song
        {
            SongName = request.SongName!.Trim(),
            SongPath = request.SongPath!.Trim(),
            Plays = request.Plays
        };

        db.Songs.Add(song);
        await db.SaveChangesAsync(ct); // Aquí SQL Server genera el ID_SONG (IDENTITY).

        return Results.Created($"/api/songs/{song.IdSong}", SongResponse.FromEntity(song));
    }

    /// <summary>Actualiza una canción existente o devuelve 404 si no existe.</summary>
    private static async Task<IResult> UpdateSong(int id, SongRequest request, PoliMusicSongDbContext db, CancellationToken ct)
    {
        var errors = request.Validate();
        if (errors.Count > 0)
        {
            return Results.ValidationProblem(errors);
        }

        var song = await db.Songs.FirstOrDefaultAsync(s => s.IdSong == id, ct);
        if (song is null)
        {
            return SongNotFound(id);
        }

        song.SongName = request.SongName!.Trim();
        song.SongPath = request.SongPath!.Trim();
        song.Plays = request.Plays;

        await db.SaveChangesAsync(ct);
        return Results.NoContent();
    }

    /// <summary>Elimina una canción existente o devuelve 404 si no existe.</summary>
    private static async Task<IResult> DeleteSong(int id, PoliMusicSongDbContext db, CancellationToken ct)
    {
        var song = await db.Songs.FirstOrDefaultAsync(s => s.IdSong == id, ct);
        if (song is null)
        {
            return SongNotFound(id);
        }

        db.Songs.Remove(song);
        await db.SaveChangesAsync(ct);
        return Results.NoContent();
    }

    /// <summary>Respuesta estándar (ProblemDetails) cuando la canción no existe.</summary>
    private static IResult SongNotFound(int id) =>
        Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Canción no encontrada",
            detail: $"No existe una canción con el identificador {id}.");
}
