using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Contracts;

/// <summary>
/// Datos que la API devuelve al cliente para representar una canción.
/// </summary>
/// <param name="IdSong">Identificador único de la canción.</param>
/// <param name="SongName">Nombre de la canción.</param>
/// <param name="SongPath">Ruta del archivo de audio.</param>
/// <param name="Plays">Cantidad de reproducciones (puede ser nula).</param>
public sealed record SongResponse(int IdSong, string SongName, string SongPath, int? Plays)
{
    /// <summary>Convierte una entidad <see cref="Song"/> en su DTO de respuesta.</summary>
    /// <param name="song">Entidad de base de datos.</param>
    /// <returns>DTO listo para enviar al cliente.</returns>
    public static SongResponse FromEntity(Song song) =>
        new(song.IdSong, song.SongName, song.SongPath, song.Plays);
}
