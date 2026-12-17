using Microsoft.EntityFrameworkCore;
using MicroserviceSongControllerV5.Models;

namespace MicroserviceSongControllerV5.Data;

/// <summary>
/// Contexto de Entity Framework Core que representa la base de datos
/// <c>BDD_PoliMusic_Song</c> y expone la tabla <c>TBL_SONG</c>.
/// </summary>
public class PoliMusicSongDbContext : DbContext
{
    /// <summary>
    /// Inicializa una nueva instancia del contexto con las opciones configuradas
    /// en el contenedor de dependencias (cadena de conexión y proveedor SQL Server).
    /// </summary>
    /// <param name="options">Opciones de configuración del contexto.</param>
    public PoliMusicSongDbContext(DbContextOptions<PoliMusicSongDbContext> options)
        : base(options)
    {
    }

    /// <summary>Conjunto de canciones (tabla <c>TBL_SONG</c>).</summary>
    public DbSet<Song> Songs => Set<Song>();

    /// <summary>
    /// Configura el mapeo entre la entidad <see cref="Song"/> y la tabla SQL <c>TBL_SONG</c>.
    /// Se usa Fluent API para respetar exactamente nombres, tipos y restricciones de la tabla.
    /// </summary>
    /// <param name="modelBuilder">Constructor del modelo de EF Core.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Song>(entity =>
        {
            // Nombre de la tabla en SQL Server.
            entity.ToTable("TBL_SONG");

            // Clave primaria: ID_SONG es IDENTITY(1,1), EF Core deja que SQL Server la genere.
            entity.HasKey(s => s.IdSong);
            entity.Property(s => s.IdSong)
                  .HasColumnName("ID_SONG")
                  .ValueGeneratedOnAdd();

            // SONG_NAME VARCHAR(50) NOT NULL.
            entity.Property(s => s.SongName)
                  .HasColumnName("SONG_NAME")
                  .HasMaxLength(50)
                  .IsUnicode(false)
                  .IsRequired();

            // SONG_PATH VARCHAR(255) NOT NULL.
            entity.Property(s => s.SongPath)
                  .HasColumnName("SONG_PATH")
                  .HasMaxLength(255)
                  .IsUnicode(false)
                  .IsRequired();

            // PLAYS INT NULL.
            entity.Property(s => s.Plays)
                  .HasColumnName("PLAYS");
        });
    }
}
