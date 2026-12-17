using MicroserviceSongControllerV5.Contracts;
using MicroserviceSongControllerV5.Services;
using Microsoft.AspNetCore.Mvc;

namespace MicroserviceSongControllerV5.Controllers;

/// <summary>
/// Controlador REST para administrar las canciones de la tabla <c>TBL_SONG</c>.
/// Expone las operaciones CRUD bajo la ruta <c>/api/songs</c> y delega la lógica
/// de negocio en <see cref="ISongService"/>, inyectado por constructor.
/// </summary>
[ApiController]
[Route("api/songs")]
public sealed class SongsController : ControllerBase
{
    private readonly ISongService _songService;

    /// <summary>
    /// Inicializa el controlador con el servicio de canciones inyectado.
    /// </summary>
    /// <param name="songService">Servicio que contiene la lógica de negocio de canciones.</param>
    public SongsController(ISongService songService)
    {
        _songService = songService ?? throw new ArgumentNullException(nameof(songService));
    }

    /// <summary>Obtiene todas las canciones registradas.</summary>
    /// <param name="cancellationToken">Token para cancelar la operación asincrónica.</param>
    /// <returns>Lista de canciones ordenadas por <c>ID_SONG</c>.</returns>
    /// <response code="200">Devuelve la lista de canciones (puede estar vacía).</response>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SongResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<SongResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var songs = await _songService.GetAllAsync(cancellationToken);
        return Ok(songs);
    }

    /// <summary>Obtiene una canción específica por su identificador.</summary>
    /// <param name="id">Identificador de la canción (<c>ID_SONG</c>).</param>
    /// <param name="cancellationToken">Token para cancelar la operación asincrónica.</param>
    /// <returns>La canción encontrada.</returns>
    /// <response code="200">Devuelve la canción solicitada.</response>
    /// <response code="404">No existe una canción con el identificador indicado.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(SongResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SongResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var song = await _songService.GetByIdAsync(id, cancellationToken);

        if (song is null)
        {
            return SongNotFound(id);
        }

        return Ok(song);
    }

    /// <summary>Registra una nueva canción.</summary>
    /// <param name="request">Datos de la canción a registrar.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asincrónica.</param>
    /// <returns>La canción creada y la ubicación del nuevo recurso.</returns>
    /// <response code="201">Canción creada correctamente; incluye la cabecera <c>Location</c>.</response>
    /// <response code="400">Los datos enviados no cumplen las reglas de validación.</response>
    [HttpPost]
    [ProducesResponseType(typeof(SongResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SongResponse>> Create(
        [FromBody] SongRequest request,
        CancellationToken cancellationToken)
    {
        var createdSong = await _songService.CreateAsync(request, cancellationToken);

        // 201 Created con Location: /api/songs/{id} y el recurso creado en el cuerpo.
        return CreatedAtAction(nameof(GetById), new { id = createdSong.IdSong }, createdSong);
    }

    /// <summary>Actualiza los datos de una canción existente.</summary>
    /// <param name="id">Identificador de la canción a actualizar.</param>
    /// <param name="request">Nuevos datos de la canción.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asincrónica.</param>
    /// <returns>Sin contenido si la actualización fue exitosa.</returns>
    /// <response code="204">Canción actualizada correctamente.</response>
    /// <response code="400">Los datos enviados no cumplen las reglas de validación.</response>
    /// <response code="404">No existe una canción con el identificador indicado.</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] SongRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _songService.UpdateAsync(id, request, cancellationToken);

        if (!updated)
        {
            return SongNotFound(id);
        }

        return NoContent();
    }

    /// <summary>Elimina una canción por su identificador.</summary>
    /// <param name="id">Identificador de la canción a eliminar.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asincrónica.</param>
    /// <returns>Sin contenido si la eliminación fue exitosa.</returns>
    /// <response code="204">Canción eliminada correctamente.</response>
    /// <response code="404">No existe una canción con el identificador indicado.</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _songService.DeleteAsync(id, cancellationToken);

        if (!deleted)
        {
            return SongNotFound(id);
        }

        return NoContent();
    }

    /// <summary>Construye una respuesta <c>404 Not Found</c> uniforme con <see cref="ProblemDetails"/>.</summary>
    /// <param name="id">Identificador de la canción no encontrada.</param>
    /// <returns>Resultado HTTP 404 con el detalle del error.</returns>
    private ObjectResult SongNotFound(int id) =>
        Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Canción no encontrada",
            detail: $"No existe una canción con el identificador {id}.");
}
