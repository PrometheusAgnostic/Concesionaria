using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using SistemaEscolar.Data;
using SistemaEscolar.Models;

namespace SistemaEscolar.Controllers
{
    public class EstudianteController : Controller
    {
        private readonly ApplicationContextEscuela _context;

        public EstudianteController(ApplicationContextEscuela context)
        {
            _context = context;
        }

        // GET: EstudianteController
        public ActionResult Index()
        {
            List<Estudiante> estudiantes = _context.Estudiantes.ToList();
            return View(estudiantes);
        }

        [HttpGet]
        public ActionResult AgregarEstudiante()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public ActionResult AgregarEstudiante(Estudiante estudiante)
        {
            // Validar
            if (ModelState.IsValid)
            {
                _context.Estudiantes.Add(estudiante);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Agregar", estudiante);
        }

        [HttpGet]
        public ActionResult AgregarEstudiantes()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AgregarEstudiantes(string nombre, string apellido, string edad)
        {
            nombre = Request.Form["Nombre"];
            apellido = Request.Form["Apellido"];
            edad = Request.Form["Edad"];

            var listaNombre = nombre.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();
            var listaApellido = apellido.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();
            var listaEdad = edad.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();

            // Crear Objeto
            List<Estudiante> propEstudiante = new List<Estudiante>();
            for (int i = 0; i < listaNombre.Count; i++)
            {
                propEstudiante.Add(new Estudiante
                {
                    Nombre = listaNombre[i],
                    Apellido = listaApellido[i],
                    Edad = int.Parse(listaEdad[i])
                });
            }

            _context.Estudiantes.AddRange(propEstudiante);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
