# MicroserviceSongV5

Microservicio REST desarrollado con **ASP.NET Core Minimal APIs** y **Entity Framework Core** para administrar las canciones de la base de datos `BDD_PoliMusic_Song` (SQL Server). Incluye documentación interactiva con **Swagger/OpenAPI**.

## Tecnologías

| Componente | Versión / Detalle |
|---|---|
| Framework | .NET 10 (`net10.0`) |
| Estilo de API | Minimal APIs (sin controladores) |
| ORM | Entity Framework Core 10.0.16 + proveedor SQL Server |
| Documentación | Swashbuckle.AspNetCore 10.3.1 (Swagger UI + OpenAPI) |
| Base de datos | SQL Server, tabla `dbo.TBL_SONG` |

## Estructura del proyecto

```text
MicroserviceSongV5/
├── Contracts/
│   ├── SongRequest.cs          # DTO de entrada + validaciones
│   └── SongResponse.cs         # DTO de salida
├── Data/
│   └── PoliMusicSongDbContext.cs  # DbContext y mapeo a TBL_SONG
├── Endpoints/
│   └── SongEndpoints.cs        # Endpoints CRUD (Minimal APIs)
├── Models/
│   └── Song.cs                 # Entidad de la tabla TBL_SONG
├── Properties/
│   └── launchSettings.json     # Perfiles de ejecución (abre /swagger)
├── appsettings.json            # Cadena de conexión a SQL Server
├── appsettings.Development.json
├── MicroserviceSongV5.csproj
├── MicroserviceSongV5.http     # Peticiones de prueba para cada endpoint
├── Program.cs                  # Configuración: DI, EF Core, Swagger y endpoints
└── README.md
```

## 1. Requisitos previos

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) o superior.
- SQL Server (Express, Developer o LocalDB) accesible en `localhost`.
- Opcional: SQL Server Management Studio (SSMS) o `sqlcmd`.

## 2. Preparar la base de datos

En la raíz de la solución se incluye el script `BDD_PoliMusic_Song.sql`, que:

1. Crea el login `usr_polimusic` (contraseña `Politecnica1`).
2. Crea la base de datos `BDD_PoliMusic_Song`.
3. Crea la tabla `dbo.TBL_SONG` con los datos de ejemplo.

Ejecútalo con un usuario con permisos de administrador en SQL Server (por ejemplo, `sa` o un miembro de `sysadmin`):

```bash
sqlcmd -S localhost -U sa -P "TU_PASSWORD" -C -i BDD_PoliMusic_Song.sql
```

También puedes abrirlo y ejecutarlo desde SSMS. Si el login y la base ya existen, el script no los duplica.

## 3. Paquetes NuGet

El archivo `.csproj` ya incluye las referencias. Para restaurar los paquetes:

```bash
dotnet restore MicroserviceSongV5/MicroserviceSongV5.csproj
```

Si necesitas instalarlos desde cero en un proyecto nuevo:

```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.16
dotnet add package Swashbuckle.AspNetCore --version 10.3.1
```

> Nota: EF Core 11 requiere .NET 11; por eso se fija la versión `10.0.16`, compatible con `net10.0`.

## 4. Configuración de la conexión

La cadena de conexión se encuentra en `appsettings.json`, sección `ConnectionStrings:DefaultConnection`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=BDD_PoliMusic_Song;User Id=usr_polimusic;Password=Politecnica1;Encrypt=False;"
}
```

`Program.cs` la lee con `GetConnectionString("DefaultConnection")` y registra el `DbContext` con `AddDbContext` (ciclo de vida `Scoped`).

## 5. Compilar y ejecutar

Desde la carpeta del proyecto:

```bash
cd MicroserviceSongV5
dotnet build
dotnet run
```

O desde la raíz de la solución:

```bash
dotnet run --project MicroserviceSongV5/MicroserviceSongV5.csproj
```

La aplicación se inicia en `http://localhost:5085` (perfil `http`).

- **Swagger UI:** http://localhost:5085/swagger
- **Documento OpenAPI (JSON):** http://localhost:5085/swagger/v1/swagger.json

## 6. Endpoints

| Verbo | Ruta | Descripción | Respuestas |
|---|---|---|---|
| `GET` | `/api/songs` | Lista todas las canciones ordenadas por `ID_SONG`. | `200 OK` |
| `GET` | `/api/songs/{id}` | Consulta una canción por su identificador. | `200 OK`, `404 Not Found` |
| `POST` | `/api/songs` | Registra una nueva canción. `ID_SONG` lo genera la base de datos. | `201 Created` + `Location`, `400 Bad Request` |
| `PUT` | `/api/songs/{id}` | Actualiza `SONG_NAME`, `SONG_PATH` y `PLAYS` de una canción existente. | `204 No Content`, `400 Bad Request`, `404 Not Found` |
| `DELETE` | `/api/songs/{id}` | Elimina una canción por su identificador. | `204 No Content`, `404 Not Found` |

### Modelo JSON

Petición (`POST` / `PUT`):

```json
{
  "songName": "Nueva Cancion",
  "songPath": "../songFiles/nueva-cancion.mp3",
  "plays": 0
}
```

Respuesta:

```json
{
  "idSong": 7,
  "songName": "Nueva Cancion",
  "songPath": "../songFiles/nueva-cancion.mp3",
  "plays": 0
}
```

### Reglas de validación (`400 Bad Request`)

- `songName`: obligatorio, máximo 50 caracteres (se eliminan espacios al inicio y al final).
- `songPath`: obligatorio, máximo 255 caracteres (se eliminan espacios al inicio y al final).
- `plays`: opcional; si se envía, no puede ser negativo.

Los errores se devuelven con el formato estándar `ValidationProblemDetails`. Los `404` usan `ProblemDetails`.

### Ejemplos con `curl`

```bash
# Listar
curl http://localhost:5085/api/songs

# Consultar por ID
curl http://localhost:5085/api/songs/1

# Crear
curl -X POST http://localhost:5085/api/songs \
  -H "Content-Type: application/json" \
  -d '{"songName":"Nueva Cancion","songPath":"../songFiles/nueva-cancion.mp3","plays":0}'

# Actualizar
curl -X PUT http://localhost:5085/api/songs/1 \
  -H "Content-Type: application/json" \
  -d '{"songName":"Adventure (Remastered)","songPath":"../songFiles/bensound-adventure.mp3","plays":25}'

# Eliminar
curl -X DELETE http://localhost:5085/api/songs/7
```

También puedes probar todos los endpoints desde `MicroserviceSongV5.http` (Visual Studio / VS Code) o directamente desde Swagger UI.

## 7. Decisiones de diseño

- **Minimal APIs:** los endpoints se declaran en `Endpoints/SongEndpoints.cs` con `MapGroup("/api/songs")`, sin controladores.
- **Mapeo explícito con Fluent API:** `PoliMusicSongDbContext` respeta los nombres de columnas (`ID_SONG`, `SONG_NAME`, `SONG_PATH`, `PLAYS`), `IDENTITY`, `VARCHAR` (`IsUnicode(false)`) y nulabilidad de la tabla original.
- **DTOs:** la API no expone ni acepta directamente la entidad `Song`, evitando que el cliente asigne `ID_SONG`.
- **Inyección de dependencias:** `PoliMusicSongDbContext` se inyecta en cada handler y se registra con `AddDbContext` (Scoped).
- **Consultas de solo lectura:** se usa `AsNoTracking()` y proyección directa a `SongResponse` en los `GET`.
- **Swagger siempre disponible:** se habilita en todos los entornos para facilitar pruebas y sustentación; en producción puede condicionarse a `app.Environment.IsDevelopment()`.
- **Sin migraciones:** el esquema ya existe y se crea con `BDD_PoliMusic_Song.sql`.

## 8. Solución de problemas

- **`Login failed for user 'usr_polimusic'` o `Cannot open database "BDD_PoliMusic_Song"`:** el script SQL no se ha ejecutado en la instancia de SQL Server. Ejecútalo con un login administrador y verifica que el servicio de SQL Server esté activo en `localhost`.
- **`The process cannot access the file ... because it is being used by another process`:** hay una instancia anterior de la API en ejecución. Detenla en Visual Studio o con `taskkill /IM MicroserviceSongV5.exe /F` y vuelve a compilar.
- **Puerto 5085 ocupado:** cambia `applicationUrl` en `Properties/launchSettings.json` o ejecuta `dotnet run --urls http://localhost:5090`.
