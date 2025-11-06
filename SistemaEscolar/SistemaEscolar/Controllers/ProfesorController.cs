using Microsoft.AspNetCore.Mvc;
using SistemaEscolar.Data;
using SistemaEscolar.Models;

namespace SistemaEscolar.Controllers
{

    public class ProfesorController : Controller
    {
        private readonly ApplicationContextEscuela _context;

        public ProfesorController(ApplicationContextEscuela context)
        {
            _context = context;
        }

        // GET: ProfesorController
        public ActionResult Index()
        {
            List<Profesor> profesores = _context.Profesores.ToList();
            return View(profesores);
        }

        [HttpGet]
        public ActionResult AgregarProfesor()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public ActionResult AgregarProfesor(Profesor profesor)
        {
            // Validar
            if (ModelState.IsValid)
            {
                _context.Profesores.Add(profesor);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("Agregar", profesor);
        }

        [HttpGet]
        public ActionResult AgregarProfesores()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AgregarProfesores(string nombre, string apellido, string especialidad, string email)
        {
            nombre = Request.Form["Nombre"];
            apellido = Request.Form["Apellido"];
            especialidad = Request.Form["Especialidad"];
            email = Request.Form["Email"];

            var listaNombre = nombre.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();
            var listaApellido = apellido.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();
            var listaEspecialidad = especialidad.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();
            var listaEmail = email.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();

            // Crear Objeto
            List<Profesor> propProfesor = new List<Profesor>();
            for (int i = 0; i < listaNombre.Count; i++)
            {
                propProfesor.Add(new Profesor
                {
                    Nombre = listaNombre[i],
                    Apellido = listaApellido[i],
                    Especialidad = listaEspecialidad[i],
                    Email = listaEmail[i]
                });
            }

            _context.Profesores.AddRange(propProfesor);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
