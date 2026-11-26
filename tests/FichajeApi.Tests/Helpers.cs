using FichajeApi.Data;
using Microsoft.EntityFrameworkCore;

namespace FichajeApi.Tests;

internal static class Helpers
{
    /// <summary>Base en memoria nueva y vacía para cada test.</summary>
    public static AppDbContext NuevaBase() =>
        new(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options);
}

/// <summary>Reloj controlable para probar reglas que dependen de la hora.</summary>
internal class RelojFalso(DateTimeOffset inicio) : TimeProvider
{
    private DateTimeOffset _ahora = inicio;

    public override DateTimeOffset GetUtcNow() => _ahora;

    public void Avanzar(TimeSpan tiempo) => _ahora += tiempo;
}
