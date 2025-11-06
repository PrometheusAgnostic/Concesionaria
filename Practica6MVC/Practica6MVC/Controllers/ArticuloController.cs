using Microsoft.AspNetCore.Mvc;
using Practica6MVC.Data;
using Practica6MVC.Models;

namespace Practica6MVC.Controllers
{
    public class ArticuloController : Controller
    {

         readonly ApplicationContextDB _context;

        public ArticuloController(ApplicationContextDB context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            List<Articulo> articulos = _context.Articulos.ToList();

            return View(articulos);
        }
    }
}
