using Microsoft.EntityFrameworkCore;
using Pixel_API.Models;

namespace Pixel_API.Data
{
    public class StoreContext : DbContext
    {
        public StoreContext(DbContextOptions<StoreContext> options) : base (options) { 
        
        }
        public DbSet<Compras> Compras { get; set; }
        public DbSet<DetalleCompra> DetalleCompras { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Proveedores> Proveedores { get; set; }

    }
}
