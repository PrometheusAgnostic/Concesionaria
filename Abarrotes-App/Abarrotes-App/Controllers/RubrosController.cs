using Abarrotes_App.Data;
using Abarrotes_App.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace Abarrotes_App.Controllers
{
    public class RubrosController : Controller
    {

        public readonly ApplicationContextAbarrote _context;

        public RubrosController(ApplicationContextAbarrote context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var rubros = _context.rubroTiendas.OrderBy(r => r.IdRubroTienda).ToList();
            
            return View(rubros);

        }

        [HttpGet]
        public IActionResult AgregarRubro()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AgregarRubro(RubroTienda rubroTienda)
        {
            if (ModelState.IsValid)
            {
                _context.rubroTiendas.Add(rubroTienda);
                _context.SaveChanges();
                return RedirectToAction("Index");

            }
            return View(rubroTienda);
        }

        [HttpGet]
        public ActionResult AgregarMultiples()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AgregarMultiples(string nombre, string detalle)
        {

            nombre = Request.Form["NombreRubro"];
            detalle = Request.Form["DetalleRubro"];

            var listaNombre = nombre.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();

            var listaDescripcion = detalle.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();


            //Crear Objeto
            List<RubroTienda> propRubros = new List<RubroTienda>();

            for (int i = 0; i < listaNombre.Count; i++)     
            {
                propRubros.Add(new RubroTienda
                {
                    NombreRubro = listaNombre[i],
                    DetalleRubro = listaDescripcion[i]
                });
            }

            _context.rubroTiendas.AddRange(propRubros);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }


    }
}
