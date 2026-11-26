using FichajeApi.Models;
using Microsoft.EntityFrameworkCore;

namespace FichajeApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Empleado> Empleados => Set<Empleado>();
    public DbSet<Fichaje> Fichajes => Set<Fichaje>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Empleado>(e =>
        {
            e.HasIndex(x => x.Legajo).IsUnique();
            e.Property(x => x.Legajo).HasMaxLength(10);
            e.Property(x => x.Nombre).HasMaxLength(100);
            e.Property(x => x.Sector).HasMaxLength(50);
        });

        modelBuilder.Entity<Fichaje>(f =>
        {
            f.HasOne(x => x.Empleado)
             .WithMany(x => x.Fichajes)
             .HasForeignKey(x => x.EmpleadoId);
            f.Property(x => x.Tipo).HasConversion<string>();
        });
    }
}
