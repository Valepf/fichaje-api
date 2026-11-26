using FichajeApi.Data;
using FichajeApi.Dtos;
using FichajeApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FichajeApi.Services;

public interface IEmpleadoService
{
    Task<List<EmpleadoDto>> ListarAsync(bool soloActivos);
    Task<EmpleadoDto?> ObtenerAsync(int id);
    Task<EmpleadoDto> CrearAsync(CrearEmpleadoDto dto);
    Task<EmpleadoDto?> ActualizarAsync(int id, ActualizarEmpleadoDto dto);
    Task<bool> DarDeBajaAsync(int id);
}

public class EmpleadoService(AppDbContext db) : IEmpleadoService
{
    public async Task<List<EmpleadoDto>> ListarAsync(bool soloActivos)
    {
        IQueryable<Empleado> query = db.Empleados.AsNoTracking();

        if (soloActivos)
            query = query.Where(e => e.Activo);

        return await query
            .OrderBy(e => e.Nombre)
            .Select(e => ADto(e))
            .ToListAsync();
    }

    public async Task<EmpleadoDto?> ObtenerAsync(int id)
    {
        var empleado = await db.Empleados.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        return empleado is null ? null : ADto(empleado);
    }

    public async Task<EmpleadoDto> CrearAsync(CrearEmpleadoDto dto)
    {
        var legajo = dto.Legajo.Trim();

        if (await db.Empleados.AnyAsync(e => e.Legajo == legajo))
            throw new ReglaNegocioException($"Ya existe un empleado con el legajo {legajo}.");

        var empleado = new Empleado
        {
            Legajo = legajo,
            Nombre = dto.Nombre.Trim(),
            Sector = dto.Sector?.Trim()
        };

        db.Empleados.Add(empleado);
        await db.SaveChangesAsync();
        return ADto(empleado);
    }

    public async Task<EmpleadoDto?> ActualizarAsync(int id, ActualizarEmpleadoDto dto)
    {
        var empleado = await db.Empleados.FindAsync(id);
        if (empleado is null) return null;

        empleado.Nombre = dto.Nombre.Trim();
        empleado.Sector = dto.Sector?.Trim();
        empleado.Activo = dto.Activo;

        await db.SaveChangesAsync();
        return ADto(empleado);
    }

    public async Task<bool> DarDeBajaAsync(int id)
    {
        var empleado = await db.Empleados.FindAsync(id);
        if (empleado is null) return false;

        empleado.Activo = false;
        await db.SaveChangesAsync();
        return true;
    }

    private static EmpleadoDto ADto(Empleado e) => new(e.Id, e.Legajo, e.Nombre, e.Sector, e.Activo);
}
