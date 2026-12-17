using System.ComponentModel.DataAnnotations;

namespace MicroserviceSongControllerV5.Contracts;

/// <summary>
/// Datos que el cliente envía para registrar o actualizar una canción.
/// Se usa un DTO en lugar de la entidad para no exponer ni permitir modificar <c>ID_SONG</c>.
/// Las anotaciones de datos permiten que ASP.NET Core valide la solicitud automáticamente
/// y devuelva <c>400 Bad Request</c> con el detalle de los errores.
/// </summary>
public sealed class SongRequest
{
    /// <summary>Nombre de la canción. Obligatorio, máximo 50 caracteres.</summary>
    [Required(ErrorMessage = "El nombre de la canción es obligatorio.")]
    [StringLength(50, ErrorMessage = "El nombre de la canción no puede superar los 50 caracteres.")]
    public string? SongName { get; set; }

    /// <summary>Ruta del archivo de audio. Obligatoria, máximo 255 caracteres.</summary>
    [Required(ErrorMessage = "La ruta de la canción es obligatoria.")]
    [StringLength(255, ErrorMessage = "La ruta de la canción no puede superar los 255 caracteres.")]
    public string? SongPath { get; set; }

    /// <summary>Cantidad de reproducciones. Opcional; si se envía no puede ser negativa.</summary>
    [Range(0, int.MaxValue, ErrorMessage = "Las reproducciones no pueden ser negativas.")]
    public int? Plays { get; set; }
}
