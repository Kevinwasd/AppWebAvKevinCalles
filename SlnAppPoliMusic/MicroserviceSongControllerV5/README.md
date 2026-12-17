# MicroserviceSongControllerV5

Microservicio REST desarrollado con **ASP.NET Core Web API basada en controladores** y **Entity Framework Core** para administrar las canciones de la base de datos `BDD_PoliMusic_Song` en **SQL Server**. Expone las operaciones CRUD bajo `/api/songs` y documenta la API con **Swagger/OpenAPI**.

## Tecnologías

| Componente | Versión / Detalle |
|---|---|
| Framework | .NET 10 (`net10.0`) |
| Estilo de API | Controladores (`ControllerBase` + atributos), sin Minimal APIs |
| ORM | Entity Framework Core 10.0.16 + proveedor SQL Server |
| Documentación | Swashbuckle.AspNetCore 10.3.1 (Swagger UI + OpenAPI) |
| Base de datos | SQL Server, base `BDD_PoliMusic_Song`, tabla `dbo.TBL_SONG` |

## Arquitectura y separación de responsabilidades

| Capa / carpeta | Responsabilidad |
|---|---|
| `Controllers/` | Recibe las peticiones HTTP, valida el modelo y traduce el resultado del servicio a códigos de estado. No contiene acceso a datos. |
| `Services/` | Contrato (`ISongService`) e implementación (`SongService`) con la lógica de negocio y el uso de EF Core. |
| `Data/` | `PoliMusicSongDbContext`: contexto de EF Core y mapeo Fluent API de la entidad a `TBL_SONG`. |
| `Models/` | Entidad `Song` que representa un registro de la tabla. |
| `Contracts/` | DTOs de entrada (`SongRequest`) y salida (`SongResponse`) con sus reglas de validación. |
| `Middleware/` | `ExceptionHandlingMiddleware`: manejo global de errores con respuestas `ProblemDetails`. |

**Inyección de dependencias:** `PoliMusicSongDbContext` se registra con `AddDbContext` (ciclo de vida `Scoped`) y `ISongService` se registra con `AddScoped<ISongService, SongService>()`. `SongsController` recibe `ISongService` por inyección de constructor.

## Estructura del proyecto

```text
MicroserviceSongControllerV5/
├── Controllers/
│   └── SongsController.cs              # Endpoints REST CRUD /api/songs
├── Contracts/
│   ├── SongRequest.cs                  # DTO de entrada + DataAnnotations
│   └── SongResponse.cs                 # DTO de salida
├── Data/
│   └── PoliMusicSongDbContext.cs       # DbContext + mapeo Fluent API a TBL_SONG
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs  # Manejo global de errores (ProblemDetails)
├── Models/
│   └── Song.cs                         # Entidad de la tabla TBL_SONG
├── Services/
│   ├── ISongService.cs                 # Interfaz de operaciones de canciones
│   └── SongService.cs                  # Implementación con EF Core
├── Properties/
│   └── launchSettings.json             # Perfiles http/https; abre /swagger
├── appsettings.json                    # Cadena de conexión a SQL Server
├── appsettings.Development.json
├── MicroserviceSongControllerV5.csproj
├── MicroserviceSongControllerV5.http   # Peticiones de prueba de todos los endpoints
├── Program.cs                          # DI, EF Core, Swagger, middleware y controladores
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
3. Crea la tabla `dbo.TBL_SONG` con registros de ejemplo.

Ejecútalo con un usuario administrador de SQL Server (por ejemplo `sa` o un miembro de `sysadmin`):

```bash
sqlcmd -S localhost -U sa -P "TU_PASSWORD" -C -i BDD_PoliMusic_Song.sql
```

También puedes abrirlo y ejecutarlo desde SSMS. Si el login y la base ya existen, el script no los duplica.

Verificación rápida:

```bash
sqlcmd -S localhost -U usr_polimusic -P "Politecnica1" -d BDD_PoliMusic_Song -C -Q "SELECT * FROM dbo.TBL_SONG;"
```

## 3. Paquetes NuGet

El archivo `.csproj` ya incluye las referencias necesarias:

```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="10.0.16" />
<PackageReference Include="Swashbuckle.AspNetCore" Version="10.3.1" />
```

Para restaurar los paquetes:

```bash
dotnet restore MicroserviceSongControllerV5/MicroserviceSongControllerV5.csproj
```

Si necesitas instalarlos desde cero en un proyecto nuevo:

```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.16
dotnet add package Swashbuckle.AspNetCore --version 10.3.1
```

> Notas de compatibilidad: EF Core 11 requiere .NET 11, por eso se fija `10.0.16` para `net10.0`. Swashbuckle 11 exige Microsoft.OpenApi 3.x y entra en conflicto con `Microsoft.AspNetCore.OpenApi` 10.x; por eso se usa Swashbuckle `10.3.1` y no se referencia el paquete OpenAPI de la plantilla.

## 4. Configuración de la conexión

La cadena de conexión está en `appsettings.json`, en `ConnectionStrings:DefaultConnection`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=BDD_PoliMusic_Song;User Id=usr_polimusic;Password=Politecnica1;Encrypt=False;"
}
```

`Program.cs` la lee con `GetConnectionString("DefaultConnection")`, valida que exista y registra el contexto con el proveedor SQL Server:

```csharp
builder.Services.AddDbContext<PoliMusicSongDbContext>(options =>
    options.UseSqlServer(connectionString));
```

> En un entorno productivo no conviene guardar credenciales en `appsettings.json`: usa `dotnet user-secrets` o variables de entorno para sobrescribir `ConnectionStrings:DefaultConnection`.

## 5. Migraciones de Entity Framework Core

**No se requieren migraciones para este proyecto.** El esquema ya existe y se crea ejecutando `BDD_PoliMusic_Song.sql`; por eso no se incluye la carpeta `Migrations/` ni el paquete `Microsoft.EntityFrameworkCore.Design`. La API solo realiza operaciones CRUD sobre la tabla existente.

Si en otro escenario partieras de una base vacía y quisieras generar el esquema con migraciones:

```bash
# 1. Agregar el paquete de diseño (solo necesario para la CLI de EF)
dotnet add MicroserviceSongControllerV5/MicroserviceSongControllerV5.csproj package Microsoft.EntityFrameworkCore.Design --version 10.0.16

# 2. Instalar la herramienta dotnet-ef (una sola vez)
dotnet tool install --global dotnet-ef --version 10.*

# 3. Crear y aplicar la migración inicial
dotnet ef migrations add InitialCreate --project MicroserviceSongControllerV5
dotnet ef database update --project MicroserviceSongControllerV5
```

> No ejecutes `database update` sobre una base que ya tiene `TBL_SONG` creada por el script: EF intentaría crear la tabla y fallaría porque no existe historial de migraciones. En este proyecto usa el script SQL.

## 6. Compilar y ejecutar

Desde la raíz de la solución:

```bash
dotnet build MicroserviceSongControllerV5/MicroserviceSongControllerV5.csproj
dotnet run --project MicroserviceSongControllerV5/MicroserviceSongControllerV5.csproj --launch-profile http
```

O desde la carpeta del proyecto:

```bash
cd MicroserviceSongControllerV5
dotnet run
```

La aplicación se inicia en `http://localhost:5168` (perfil `http`).

- **Swagger UI:** http://localhost:5168/swagger
- **Documento OpenAPI (JSON):** http://localhost:5168/swagger/v1/swagger.json

En Visual Studio: abre `SlnAppPoliMusic.sln`, ubica el proyecto en la carpeta de solución `MicroserviceSongControllerV5_NET10_CONTROLLERS`, establécelo como proyecto de inicio y presiona `F5` (o `Ctrl+F5`).

## 7. Endpoints

| Verbo | Ruta | Descripción | Respuestas |
|---|---|---|---|
| `GET` | `/api/songs` | Lista todas las canciones ordenadas por `ID_SONG`. | `200 OK` |
| `GET` | `/api/songs/{id}` | Consulta una canción por su identificador. | `200 OK`, `404 Not Found` |
| `POST` | `/api/songs` | Registra una nueva canción. `ID_SONG` lo genera SQL Server. | `201 Created` + `Location`, `400 Bad Request` |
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

- `songName`: obligatorio, máximo 50 caracteres; se eliminan espacios al inicio y al final antes de guardar.
- `songPath`: obligatorio, máximo 255 caracteres; se eliminan espacios al inicio y al final antes de guardar.
- `plays`: opcional (puede ser `null`); si se envía, no puede ser negativo.

Ejemplo de respuesta `400` (`application/problem+json`):

```json
{
  "title": "Datos inválidos",
  "status": 400,
  "detail": "Se encontraron errores de validación en la solicitud.",
  "instance": "/api/songs",
  "errors": {
    "plays": ["Las reproducciones no pueden ser negativas."],
    "songName": ["El nombre de la canción es obligatorio."]
  }
}
```

Los `404` y los errores `500` también usan `ProblemDetails`:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Canción no encontrada",
  "status": 404,
  "detail": "No existe una canción con el identificador 999999.",
  "traceId": "..."
}
```

### Ejemplos con `curl`

```bash
# Listar
curl http://localhost:5168/api/songs

# Consultar por ID
curl http://localhost:5168/api/songs/1

# Crear
curl -X POST http://localhost:5168/api/songs \
  -H "Content-Type: application/json" \
  -d '{"songName":"Nueva Cancion","songPath":"../songFiles/nueva-cancion.mp3","plays":0}'

# Actualizar
curl -X PUT http://localhost:5168/api/songs/1 \
  -H "Content-Type: application/json" \
  -d '{"songName":"Adventure (Remastered)","songPath":"../songFiles/bensound-adventure.mp3","plays":25}'

# Eliminar
curl -X DELETE http://localhost:5168/api/songs/7
```

También puedes probar todos los endpoints desde `MicroserviceSongControllerV5.http` (Visual Studio / VS Code) o directamente desde Swagger UI.

## 8. Decisiones de diseño y buenas prácticas

- **Controladores:** `SongsController` usa `[ApiController]`, `[Route("api/songs")]` y atributos HTTP (`[HttpGet]`, `[HttpPost]`, `[HttpPut]`, `[HttpDelete]`). No se usa `MapGet`/`MapPost` ni Minimal APIs.
- **Servicio con interfaz:** el controlador depende de `ISongService`; la implementación `SongService` concentra la lógica y el acceso a datos. El registro `AddScoped<ISongService, SongService>()` garantiza una instancia por solicitud, igual que el `DbContext`.
- **DTOs:** la API no expone ni acepta la entidad `Song`, de modo que el cliente no puede asignar `ID_SONG` ni columnas no previstas.
- **Mapeo explícito con Fluent API:** `PoliMusicSongDbContext` respeta nombres de columnas (`ID_SONG`, `SONG_NAME`, `SONG_PATH`, `PLAYS`), `IDENTITY`, `VARCHAR` (`IsUnicode(false)`) y nulabilidad de la tabla original.
- **Consultas de solo lectura:** los `GET` usan `AsNoTracking()` y proyección directa a `SongResponse`.
- **Validación en dos niveles:** `[ApiController]` valida `SongRequest` con DataAnnotations y devuelve `400`; además, `SongService` revalida con `Validator.TryValidateObject` por si se invoca desde otro componente.
- **Manejo de errores centralizado:** `ExceptionHandlingMiddleware` captura excepciones no controladas, las registra con `ILogger` y devuelve `ProblemDetails` sin exponer detalles internos en un `500`.
- **Asincronía y cancelación:** todos los métodos usan `async/await` y reciben `CancellationToken`.
- **Swagger siempre disponible:** se habilita en todos los entornos para facilitar pruebas y sustentación; en producción puede condicionarse a `app.Environment.IsDevelopment()`. Se incluyen los comentarios XML del código en la documentación.
- **Sin migraciones:** el esquema se administra con `BDD_PoliMusic_Song.sql`; la API no modifica la estructura de la base.

## 9. Solución de problemas

- **`Login failed for user 'usr_polimusic'` o `Cannot open database "BDD_PoliMusic_Song"`:** el script SQL no se ha ejecutado en la instancia de SQL Server. Ejecútalo con un login administrador y verifica que el servicio de SQL Server esté activo en `localhost`.
- **`The process cannot access the file ... because it is being used by another process`:** hay una instancia anterior de la API en ejecución. Detenla en Visual Studio o con `taskkill /IM MicroserviceSongControllerV5.exe /F` y vuelve a compilar.
- **Puerto 5168 ocupado:** cambia `applicationUrl` en `Properties/launchSettings.json` o ejecuta `dotnet run --urls http://localhost:5090`.
- **Error de compilación por paquetes:** ejecuta `dotnet restore` y confirma que las versiones sean `Microsoft.EntityFrameworkCore.SqlServer 10.0.16` y `Swashbuckle.AspNetCore 10.3.1`.
