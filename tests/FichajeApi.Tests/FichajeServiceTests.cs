using FichajeApi.Data;
using FichajeApi.Models;
using FichajeApi.Options;
using FichajeApi.Services;


namespace FichajeApi.Tests;

public class FichajeServiceTests
{
    private static readonly DateTimeOffset Lunes8am = new(2026, 11, 23, 11, 0, 0, TimeSpan.Zero);

    private static (FichajeService servicio, RelojFalso reloj, int empleadoId) Preparar(AppDbContext db, bool activo = true)
    {
        var empleado = new Empleado { Legajo = "1001", Nombre = "Ana Pérez", Activo = activo };
        db.Empleados.Add(empleado);
        db.SaveChanges();

        var reloj = new RelojFalso(Lunes8am);
        var opciones = Microsoft.Extensions.Options.Options.Create(new FichajeOptions { MinutosEntreFichajes = 1 });
        return (new FichajeService(db, opciones, reloj), reloj, empleado.Id);
    }

    [Fact]
    public async Task EntradaYLuegoSalida_SeRegistranAmbas()
    {
        using var db = Helpers.NuevaBase();
        var (servicio, reloj, id) = Preparar(db);

        await servicio.RegistrarAsync(id, TipoFichaje.Entrada);
        reloj.Avanzar(TimeSpan.FromHours(8));
        await servicio.RegistrarAsync(id, TipoFichaje.Salida);

        var fichajes = await servicio.ListarAsync(id, null, null);
        Assert.NotNull(fichajes);
        Assert.Equal(new[] { TipoFichaje.Entrada, TipoFichaje.Salida }, fichajes.Select(f => f.Tipo));
    }

    [Fact]
    public async Task SalidaSinEntrada_LanzaReglaNegocio()
    {
        using var db = Helpers.NuevaBase();
        var (servicio, _, id) = Preparar(db);

        await Assert.ThrowsAsync<ReglaNegocioException>(() => servicio.RegistrarAsync(id, TipoFichaje.Salida));
    }

    [Fact]
    public async Task DosEntradasSeguidas_LanzaReglaNegocio()
    {
        using var db = Helpers.NuevaBase();
        var (servicio, reloj, id) = Preparar(db);

        await servicio.RegistrarAsync(id, TipoFichaje.Entrada);
        reloj.Avanzar(TimeSpan.FromHours(1));

        await Assert.ThrowsAsync<ReglaNegocioException>(() => servicio.RegistrarAsync(id, TipoFichaje.Entrada));
    }

    [Fact]
    public async Task FichajeDuplicadoEnMenosDeUnMinuto_LanzaReglaNegocio()
    {
        using var db = Helpers.NuevaBase();
        var (servicio, reloj, id) = Preparar(db);

        await servicio.RegistrarAsync(id, TipoFichaje.Entrada);
        reloj.Avanzar(TimeSpan.FromSeconds(20));

        await Assert.ThrowsAsync<ReglaNegocioException>(() => servicio.RegistrarAsync(id, TipoFichaje.Salida));
    }

    [Fact]
    public async Task EmpleadoInexistente_DevuelveNull()
    {
        using var db = Helpers.NuevaBase();
        var (servicio, _, _) = Preparar(db);

        Assert.Null(await servicio.RegistrarAsync(999, TipoFichaje.Entrada));
    }

    [Fact]
    public async Task EmpleadoDadoDeBaja_NoPuedeFichar()
    {
        using var db = Helpers.NuevaBase();
        var (servicio, _, id) = Preparar(db, activo: false);

        await Assert.ThrowsAsync<ReglaNegocioException>(() => servicio.RegistrarAsync(id, TipoFichaje.Entrada));
    }
}
