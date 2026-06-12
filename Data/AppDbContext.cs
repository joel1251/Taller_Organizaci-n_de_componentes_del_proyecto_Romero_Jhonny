using Microsoft.EntityFrameworkCore;
using TechStoreMVC.Models;

namespace TechStoreMVC.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Categoria> Categorias { get; set; }

    public DbSet<Proveedor> Proveedores { get; set; }

    public DbSet<Producto> Productos { get; set; }

    public DbSet<Cliente> Clientes { get; set; }

    public DbSet<Venta> Ventas { get; set; }

    public DbSet<DetalleVenta> DetalleVentas { get; set; }
}