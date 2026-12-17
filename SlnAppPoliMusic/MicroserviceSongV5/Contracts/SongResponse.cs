using MicroserviceSongV5.Models;

namespace MicroserviceSongV5.Contracts;

/// <summary>
/// Datos que la API devuelve al cliente para representar una canción.
/// </summary>
public record SongResponse(int IdSong, string SongName, string SongPath, int? Plays)
{
    /// <summary>Convierte una entidad Song en su DTO de respuesta.</summary>
    public static SongResponse FromEntity(Song song) =>
        new(song.IdSong, song.SongName, song.SongPath, song.Plays);
}
