using Microsoft.EntityFrameworkCore;
using CatalogoDeProductos.Models;

namespace CatalogoDeProductos.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Producto> Productos { get; set; }
    }
}