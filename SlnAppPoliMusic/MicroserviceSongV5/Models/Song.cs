namespace MicroserviceSongV5.Models;

/// <summary>
/// Entidad que representa un registro de la tabla TBL_SONG.
/// Las propiedades se llaman igual que las columnas para que el mapeo sea directo.
/// </summary>
public class Song
{
    /// <summary>Identificador único de la canción (columna ID_SONG, IDENTITY).</summary>
    public int IdSong { get; set; }

    /// <summary>Nombre de la canción (columna SONG_NAME, VARCHAR(50) NOT NULL).</summary>
    public string SongName { get; set; } = string.Empty;

    /// <summary>Ruta del archivo de audio (columna SONG_PATH, VARCHAR(255) NOT NULL).</summary>
    public string SongPath { get; set; } = string.Empty;

    /// <summary>Cantidad de reproducciones (columna PLAYS, INT NULL).</summary>
    public int? Plays { get; set; }
}
