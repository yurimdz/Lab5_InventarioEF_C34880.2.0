using CatalogoDeProductos.Data;
using CatalogoDeProductos.Models;

namespace CatalogoDeProductos.Repositories
{
    public class ProductoRepository : IProductoRepository
    {
        private readonly AppDbContext _context;

        public ProductoRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Producto> ObtenerTodos() => _context.Productos.ToList();

        public Producto ObtenerPorId(int id) => _context.Productos.Find(id);

        public void Agregar(Producto p)
        {
            _context.Productos.Add(p);
            _context.SaveChanges();
        }

        public void Actualizar(Producto p)
        {
            _context.Productos.Update(p);
            _context.SaveChanges();
        }

        public void Eliminar(int id)
        {
            var p = ObtenerPorId(id);
            if (p != null)
            {
                _context.Productos.Remove(p);
                _context.SaveChanges();
            }
        }
    }
}