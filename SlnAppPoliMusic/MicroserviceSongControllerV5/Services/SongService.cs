using System.ComponentModel.DataAnnotations;
using MicroserviceSongControllerV5.Contracts;
using MicroserviceSongControllerV5.Data;
using MicroserviceSongControllerV5.Models;
using Microsoft.EntityFrameworkCore;

namespace MicroserviceSongControllerV5.Services;

/// <summary>
/// Implementación de <see cref="ISongService"/> usando Entity Framework Core.
/// Contiene la lógica de negocio y el acceso a datos de la tabla <c>TBL_SONG</c>.
/// Se registra en el contenedor de dependencias con ciclo de vida <c>Scoped</c>.
/// </summary>
public sealed class SongService : ISongService
{
    private readonly PoliMusicSongDbContext _context;

    /// <summary>
    /// Inicializa el servicio con el contexto de base de datos inyectado.
    /// </summary>
    /// <param name="context">Contexto de EF Core para la base <c>BDD_PoliMusic_Song</c>.</param>
    public SongService(PoliMusicSongDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<SongResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // AsNoTracking mejora el rendimiento en consultas de solo lectura.
        // La proyección directa a SongResponse evita cargar columnas innecesarias.
        return await _context.Songs
                             .AsNoTracking()
                             .OrderBy(s => s.IdSong)
                             .Select(s => new SongResponse(s.IdSong, s.SongName, s.SongPath, s.Plays))
                             .ToListAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<SongResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var song = await _context.Songs
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(s => s.IdSong == id, cancellationToken);

        return song is null ? null : SongResponse.FromEntity(song);
    }

    /// <inheritdoc />
    public async Task<SongResponse> CreateAsync(SongRequest request, CancellationToken cancellationToken = default)
    {
        EnsureValidRequest(request);

        var song = new Song
        {
            // Se eliminan espacios al inicio y al final para no almacenar datos sucios.
            SongName = request.SongName!.Trim(),
            SongPath = request.SongPath!.Trim(),
            Plays = request.Plays
        };

        _context.Songs.Add(song);
        await _context.SaveChangesAsync(cancellationToken); // SQL Server genera el ID_SONG (IDENTITY).

        return SongResponse.FromEntity(song);
    }

    /// <inheritdoc />
    public async Task<bool> UpdateAsync(int id, SongRequest request, CancellationToken cancellationToken = default)
    {
        EnsureValidRequest(request);

        var song = await _context.Songs
                                 .FirstOrDefaultAsync(s => s.IdSong == id, cancellationToken);

        if (song is null)
        {
            return false;
        }

        song.SongName = request.SongName!.Trim();
        song.SongPath = request.SongPath!.Trim();
        song.Plays = request.Plays;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <inheritdoc />
    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var song = await _context.Songs
                                 .FirstOrDefaultAsync(s => s.IdSong == id, cancellationToken);

        if (song is null)
        {
            return false;
        }

        _context.Songs.Remove(song);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    /// <summary>
    /// Valida el DTO con las mismas anotaciones que usa el controlador. De esta forma el
    /// servicio también queda protegido si se invoca desde otro componente que no sea la API.
    /// </summary>
    /// <param name="request">Solicitud a validar.</param>
    /// <exception cref="ArgumentNullException">Si la solicitud es nula.</exception>
    /// <exception cref="ValidationException">Si alguna regla de validación no se cumple.</exception>
    private static void EnsureValidRequest(SongRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        var validationResults = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(
            request,
            new ValidationContext(request),
            validationResults,
            validateAllProperties: true);

        if (!isValid)
        {
            var message = string.Join(" ", validationResults.Select(r => r.ErrorMessage));
            throw new ValidationException(message);
        }
    }
}
