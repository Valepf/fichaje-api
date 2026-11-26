using FichajeApi.Data;
using FichajeApi.Dtos;
using FichajeApi.Models;
using FichajeApi.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace FichajeApi.Services;

public interface IFichajeService
{
    /// <returns>El fichaje creado, o null si el empleado no existe.</returns>
    Task<FichajeDto?> RegistrarAsync(int empleadoId, TipoFichaje tipo);

    /// <returns>Los fichajes del rango, o null si el empleado no existe.</returns>
    Task<List<FichajeDto>?> ListarAsync(int empleadoId, DateOnly? desde, DateOnly? hasta);
}

public class FichajeService(AppDbContext db, IOptions<FichajeOptions> opciones, TimeProvider reloj) : IFichajeService
{
    private readonly FichajeOptions _opciones = opciones.Value;

    public async Task<FichajeDto?> RegistrarAsync(int empleadoId, TipoFichaje tipo)
    {
        var empleado = await db.Empleados.FindAsync(empleadoId);
        if (empleado is null) return null;

        if (!empleado.Activo)
            throw new ReglaNegocioException("El empleado está dado de baja y no puede fichar.");

        var ahora = reloj.GetUtcNow().UtcDateTime;

        var ultimo = await db.Fichajes
            .Where(f => f.EmpleadoId == empleadoId)
            .OrderByDescending(f => f.FechaHora)
            .FirstOrDefaultAsync();

        // Reglas del reloj de fichaje
        switch (tipo)
        {
            case TipoFichaje.Entrada when ultimo?.Tipo == TipoFichaje.Entrada:
                throw new ReglaNegocioException("Ya tiene una entrada abierta; primero tiene que fichar la salida.");
            case TipoFichaje.Salida when ultimo is null || ultimo.Tipo == TipoFichaje.Salida:
                throw new ReglaNegocioException("No puede fichar la salida sin una entrada previa.");
        }

        if (ultimo is not null && ahora - ultimo.FechaHora < TimeSpan.FromMinutes(_opciones.MinutosEntreFichajes))
            throw new ReglaNegocioException($"Tienen que pasar al menos {_opciones.MinutosEntreFichajes} minuto(s) entre fichajes.");

        var fichaje = new Fichaje { EmpleadoId = empleadoId, Tipo = tipo, FechaHora = ahora };
        db.Fichajes.Add(fichaje);
        await db.SaveChangesAsync();

        return ADto(fichaje);
    }

    public async Task<List<FichajeDto>?> ListarAsync(int empleadoId, DateOnly? desde, DateOnly? hasta)
    {
        if (!await db.Empleados.AnyAsync(e => e.Id == empleadoId)) return null;

        var query = db.Fichajes.AsNoTracking().Where(f => f.EmpleadoId == empleadoId);

        if (desde is { } d)
        {
            var inicio = d.ToDateTime(TimeOnly.MinValue);
            query = query.Where(f => f.FechaHora >= inicio);
        }

        if (hasta is { } h)
        {
            var fin = h.AddDays(1).ToDateTime(TimeOnly.MinValue);
            query = query.Where(f => f.FechaHora < fin);
        }

        return await query
            .OrderBy(f => f.FechaHora)
            .Select(f => ADto(f))
            .ToListAsync();
    }

    private static FichajeDto ADto(Fichaje f) => new(f.Id, f.EmpleadoId, f.Tipo, f.FechaHora);
}
