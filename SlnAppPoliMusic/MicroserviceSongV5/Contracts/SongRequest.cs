namespace MicroserviceSongV5.Contracts;

/// <summary>
/// Datos que el cliente envía para crear o actualizar una canción.
/// Se usa un DTO en lugar de la entidad para no exponer ni permitir modificar ID_SONG.
/// </summary>
public record SongRequest(string? SongName, string? SongPath, int? Plays)
{
    /// <summary>
    /// Valida las reglas de negocio básicas antes de guardar en la base de datos.
    /// Devuelve un diccionario con los errores encontrados (vacío si todo es válido).
    /// </summary>
    public Dictionary<string, string[]> Validate()
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(SongName))
        {
            errors["songName"] = ["El nombre de la canción es obligatorio."];
        }
        else if (SongName.Trim().Length > 50)
        {
            errors["songName"] = ["El nombre de la canción no puede superar los 50 caracteres."];
        }

        if (string.IsNullOrWhiteSpace(SongPath))
        {
            errors["songPath"] = ["La ruta de la canción es obligatoria."];
        }
        else if (SongPath.Trim().Length > 255)
        {
            errors["songPath"] = ["La ruta de la canción no puede superar los 255 caracteres."];
        }

        if (Plays is < 0)
        {
            errors["plays"] = ["Las reproducciones no pueden ser negativas."];
        }

        return errors;
    }
}
