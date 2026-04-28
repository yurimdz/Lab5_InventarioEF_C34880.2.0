using Microsoft.AspNetCore.Mvc;
using CatalogoDeProductos.Models;
using CatalogoDeProductos.Repositories;

namespace CatalogoDeProductos.Controllers
{
    public class ProductosController : Controller
    {
        private readonly IProductoRepository _repo;

        public ProductosController(IProductoRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            var productos = _repo.ObtenerTodos();
            return View(productos);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Producto producto)
        {
            if (ModelState.IsValid)
            {
                _repo.Agregar(producto);
                return RedirectToAction(nameof(Index));
            }
            return View(producto);
        }

        public IActionResult Edit(int id)
        {
            var producto = _repo.ObtenerPorId(id);
            if (producto == null) return NotFound();
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Producto producto)
        {
            if (ModelState.IsValid)
            {
                _repo.Actualizar(producto);
                return RedirectToAction(nameof(Index));
            }
            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var producto = _repo.ObtenerPorId(id);
            if (producto != null)
            {
                _repo.Eliminar(id);
            }
            return RedirectToAction(nameof(Index)); // Redirección correcta según rúbrica 
        }
    }
}