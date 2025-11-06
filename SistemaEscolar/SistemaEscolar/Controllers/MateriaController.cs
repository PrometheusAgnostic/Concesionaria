using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using SistemaEscolar.Data;
using SistemaEscolar.Models;

namespace SistemaEscolar.Controllers
{
    public class MateriaController : Controller
    {
        private readonly ApplicationContextEscuela _context;

        public MateriaController(ApplicationContextEscuela context)
        {
            _context = context;
        }

        // GET: MateriaController
        public ActionResult Index()
        {
            List<Materia> materias = _context.Materias.ToList();
            return View(materias);
        }

        [HttpGet]
        public ActionResult AgregarMateria()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public ActionResult AgregarMateria(Materia materia)
        {
            // Validar
            if (ModelState.IsValid)
            {
                _context.Materias.Add(materia);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Agregar", materia);
        }

        [HttpGet]
        public ActionResult AgregarMaterias()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AgregarMaterias(string nombre, string creditos)
        {
            nombre = Request.Form["Nombre"];
            creditos = Request.Form["Creditos"];

            var listaNombre = nombre.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();
            var listaCreditos = creditos.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();

            // Crear Objeto
            List<Materia> propMateria = new List<Materia>();
            for (int i = 0; i < listaNombre.Count; i++)
            {
                propMateria.Add(new Materia
                {
                    Nombre = listaNombre[i],
                    Creditos = int.Parse(listaCreditos[i])
                });
            }

            _context.Materias.AddRange(propMateria);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}