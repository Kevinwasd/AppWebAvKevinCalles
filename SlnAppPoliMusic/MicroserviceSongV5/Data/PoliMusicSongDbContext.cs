using Microsoft.EntityFrameworkCore;
using MicroserviceSongV5.Models;

namespace MicroserviceSongV5.Data;

/// <summary>
/// Contexto de Entity Framework Core que representa la base de datos BDD_PoliMusic_Song.
/// </summary>
public class PoliMusicSongDbContext : DbContext
{
    public PoliMusicSongDbContext(DbContextOptions<PoliMusicSongDbContext> options)
        : base(options)
    {
    }

    /// <summary>Conjunto de canciones (tabla TBL_SONG).</summary>
    public DbSet<Song> Songs => Set<Song>();

    /// <summary>
    /// Configura el mapeo entre la entidad Song y la tabla SQL TBL_SONG.
    /// Se usa Fluent API para respetar exactamente nombres, tipos y restricciones de la tabla.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Song>(entity =>
        {
            // Nombre de la tabla en SQL Server.
            entity.ToTable("TBL_SONG");

            // Clave primaria: ID_SONG es IDENTITY(1,1), EF Core la genera al insertar.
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
