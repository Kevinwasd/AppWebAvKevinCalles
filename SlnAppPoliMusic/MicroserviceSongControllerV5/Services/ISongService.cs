using MicroserviceSongControllerV5.Contracts;

namespace MicroserviceSongControllerV5.Services;

/// <summary>
/// Contrato de las operaciones de negocio relacionadas con las canciones.
/// El controlador depende de esta abstracción y no directamente del <c>DbContext</c>.
/// </summary>
public interface ISongService
{
    /// <summary>Obtiene todas las canciones registradas, ordenadas por identificador.</summary>
    /// <param name="cancellationToken">Token para cancelar la operación asincrónica.</param>
    /// <returns>Lista de canciones como DTOs de respuesta.</returns>
    Task<IReadOnlyList<SongResponse>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>Busca una canción por su identificador.</summary>
    /// <param name="id">Identificador de la canción (<c>ID_SONG</c>).</param>
    /// <param name="cancellationToken">Token para cancelar la operación asincrónica.</param>
    /// <returns>La canción encontrada o <c>null</c> si no existe.</returns>
    Task<SongResponse?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Registra una nueva canción y devuelve el registro creado con su identificador.</summary>
    /// <param name="request">Datos de la canción a registrar.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asincrónica.</param>
    /// <returns>La canción creada, incluyendo el <c>ID_SONG</c> generado por SQL Server.</returns>
    Task<SongResponse> CreateAsync(SongRequest request, CancellationToken cancellationToken = default);

    /// <summary>Actualiza los datos de una canción existente.</summary>
    /// <param name="id">Identificador de la canción a actualizar.</param>
    /// <param name="request">Nuevos datos de la canción.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asincrónica.</param>
    /// <returns><c>true</c> si la canción existía y se actualizó; <c>false</c> si no existe.</returns>
    Task<bool> UpdateAsync(int id, SongRequest request, CancellationToken cancellationToken = default);

    /// <summary>Elimina una canción por su identificador.</summary>
    /// <param name="id">Identificador de la canción a eliminar.</param>
    /// <param name="cancellationToken">Token para cancelar la operación asincrónica.</param>
    /// <returns><c>true</c> si la canción existía y se eliminó; <c>false</c> si no existe.</returns>
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
