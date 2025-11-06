using CRUDProducto.Data;
using CRUDProducto.Models;
using Microsoft.AspNetCore.Mvc;

namespace CRUDProducto.Controllers
{
    public class ProductoController : Controller
    {

      public  readonly ApplicationContext _context;

        public ProductoController(ApplicationContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<Producto> productos = _context.Productos.ToList();
            return View(productos);
        }


        [HttpGet]
        public IActionResult Agregar()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Agregar(Producto producto)
        {
            if (ModelState.IsValid)
            {
                _context.Productos.Add(producto);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(producto);
        }
    }
}
