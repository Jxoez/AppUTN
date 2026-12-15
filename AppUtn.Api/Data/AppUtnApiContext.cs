using Microsoft.EntityFrameworkCore;

public class AppUtnApiContext(DbContextOptions<AppUtnApiContext> options) : DbContext(options)
{
    public DbSet<AppUtn.Entidades.Cliente> Clientes { get; set; } = default!;
    public DbSet<AppUtn.Entidades.Factura> Facturas { get; set; } = default!;
    public DbSet<AppUtn.Entidades.FacturaDetalle> FacturaDetalles { get; set; } = default!;
    public DbSet<AppUtn.Entidades.Producto> Productos { get; set; } = default!;
    public DbSet<AppUtn.Entidades.Proveedor> Proveedores { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
