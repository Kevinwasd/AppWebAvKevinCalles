namespace MicroserviceSongControllerV5.Models;

/// <summary>
/// Entidad que representa un registro de la tabla <c>TBL_SONG</c>.
/// Las propiedades se llaman igual que las columnas para que el mapeo sea directo.
/// </summary>
public class Song
{
    /// <summary>Identificador único de la canción (columna <c>ID_SONG</c>, IDENTITY).</summary>
    public int IdSong { get; set; }

    /// <summary>Nombre de la canción (columna <c>SONG_NAME</c>, VARCHAR(50) NOT NULL).</summary>
    public string SongName { get; set; } = string.Empty;

    /// <summary>Ruta del archivo de audio (columna <c>SONG_PATH</c>, VARCHAR(255) NOT NULL).</summary>
    public string SongPath { get; set; } = string.Empty;

    /// <summary>Cantidad de reproducciones (columna <c>PLAYS</c>, INT NULL).</summary>
    public int? Plays { get; set; }
}
