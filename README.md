# Fichaje API · .NET 8

![Build y tests](https://github.com/Valepf/fichaje-api/actions/workflows/dotnet.yml/badge.svg)

API REST para registrar entradas y salidas de personal, inspirada en un sistema real de fichaje que desarrollé para un taller naval.

Es un proyecto de práctica backend con **ASP.NET Core 8, C# 12, Entity Framework Core, SQLite y xUnit**, con un panel web simple para probarla.

![Panel de fichaje](docs/panel.png)

## Qué muestra

| Tema | Dónde |
|---|---|
| API REST con controllers, rutas, verbos HTTP e `IActionResult` | `Controllers/` |
| Validaciones con Data Annotations + `ModelState` automático (`[ApiController]`) | `Dtos/` |
| Códigos HTTP correctos: 200, 201, 204, 400, 404, 409 | `Controllers/` |
| Inyección de dependencias (interfaces + `AddScoped`) | `Program.cs`, `Services/` |
| EF Core: `DbContext`, `DbSet`, relaciones, índice único, consultas LINQ | `Data/`, `Services/` |
| Async/await y manejo de excepciones con `try/catch` | `Services/`, `Controllers/` |
| Configuración tipada con `IOptions` y `appsettings.json` | `Options/` |
| Records, propiedades `init`, primary constructors, collection expressions | todo el proyecto |
| Minimal API (`/health`) | `Program.cs` |
| Pruebas unitarias con base en memoria y reloj falso (`TimeProvider`) | `tests/` |
| Panel web en HTML, CSS y JavaScript que consume la API con `fetch` | `wwwroot/index.html` |
| CI con GitHub Actions: compila y corre los tests en cada push | `.github/workflows/` |

## Reglas de negocio

- El legajo es único.
- Las bajas son lógicas (el empleado queda inactivo).
- Un empleado dado de baja no puede fichar.
- No se puede fichar salida sin una entrada previa, ni dos entradas seguidas.
- Entre dos fichajes tiene que pasar un mínimo de minutos (configurable), para evitar duplicados del reloj.

## Cómo correrlo

Requisito: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
# desde la carpeta raíz del repo
dotnet new sln -n FichajeApi
dotnet sln add src/FichajeApi tests/FichajeApi.Tests

dotnet test                       # corre las pruebas
dotnet run --project src/FichajeApi
```

- Panel: `http://localhost:5000`
- Swagger: `http://localhost:5000/swagger`

> Entre dos fichajes del mismo empleado tiene que pasar al menos 1 minuto (`MinutosEntreFichajes` en `appsettings.json`). Para probar rápido, ponelo en `0`.
En `src/FichajeApi/FichajeApi.http` hay pedidos de ejemplo para probar desde VS Code o Visual Studio.

## Endpoints

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/empleados?soloActivos=true` | Lista empleados |
| GET | `/api/empleados/{id}` | Un empleado |
| POST | `/api/empleados` | Alta |
| PUT | `/api/empleados/{id}` | Modificación |
| DELETE | `/api/empleados/{id}` | Baja lógica |
| POST | `/api/empleados/{id}/fichajes` | Registrar `Entrada` o `Salida` |
| GET | `/api/empleados/{id}/fichajes?desde=2026-11-01&hasta=2026-11-30` | Fichajes por rango |
| GET | `/health` | Estado de la API |

## Próximos pasos (para practicar)

- [ ] Endpoint `GET /api/empleados/{id}/horas?desde=&hasta=` que calcule las horas trabajadas emparejando entradas y salidas.
- [ ] Paginación en el listado de empleados (`pagina`, `tamanio`).
- [ ] Reemplazar `EnsureCreated` por migraciones de EF Core.
- [ ] Pruebas de integración de los endpoints con `WebApplicationFactory<Program>`.
- [ ] Publicar un evento en Kafka cada vez que se registra un fichaje (productor) y un servicio que lo consuma.
- [ ] Middleware global de errores en lugar del `try/catch` en cada controller.
