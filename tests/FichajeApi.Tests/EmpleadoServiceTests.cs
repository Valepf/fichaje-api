using FichajeApi.Dtos;
using FichajeApi.Services;

namespace FichajeApi.Tests;

public class EmpleadoServiceTests
{
    [Fact]
    public async Task Crear_ConDatosValidos_DevuelveEmpleadoActivo()
    {
        using var db = Helpers.NuevaBase();
        var servicio = new EmpleadoService(db);

        var creado = await servicio.CrearAsync(new CrearEmpleadoDto { Legajo = " 1001 ", Nombre = "Ana Pérez" });

        Assert.True(creado.Id > 0);
        Assert.Equal("1001", creado.Legajo); // se recortan los espacios
        Assert.True(creado.Activo);
    }

    [Fact]
    public async Task Crear_ConLegajoRepetido_LanzaReglaNegocio()
    {
        using var db = Helpers.NuevaBase();
        var servicio = new EmpleadoService(db);
        await servicio.CrearAsync(new CrearEmpleadoDto { Legajo = "1001", Nombre = "Ana Pérez" });

        await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            servicio.CrearAsync(new CrearEmpleadoDto { Legajo = "1001", Nombre = "Otra Persona" }));
    }

    [Fact]
    public async Task DarDeBaja_NoApareceEnListadoDeActivos()
    {
        using var db = Helpers.NuevaBase();
        var servicio = new EmpleadoService(db);
        var ana = await servicio.CrearAsync(new CrearEmpleadoDto { Legajo = "1001", Nombre = "Ana Pérez" });
        await servicio.CrearAsync(new CrearEmpleadoDto { Legajo = "1002", Nombre = "Bruno Díaz" });

        await servicio.DarDeBajaAsync(ana.Id);
        var activos = await servicio.ListarAsync(soloActivos: true);

        Assert.Single(activos);
        Assert.Equal("1002", activos[0].Legajo);
    }

    [Fact]
    public async Task Obtener_IdInexistente_DevuelveNull()
    {
        using var db = Helpers.NuevaBase();
        var servicio = new EmpleadoService(db);

        Assert.Null(await servicio.ObtenerAsync(999));
    }
}
