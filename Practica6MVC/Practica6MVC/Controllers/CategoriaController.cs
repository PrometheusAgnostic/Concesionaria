using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Practica6MVC.Data;
using Practica6MVC.Models;
using System;

namespace Practica6MVC.Controllers
{
    public class CategoriaController : Controller

    {
        readonly ApplicationContextDB _context;

        public CategoriaController(ApplicationContextDB context)
        {
            _context = context;
        }


        // GET: CategoriaController
        public ActionResult Index()
        {
            List<Categoria> categorias = _context.Categoria.ToList();

            return View(categorias);
        }


       [HttpGet]
       public ActionResult Agregar()
        {
            return View();
        }


        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public ActionResult Agregar(Categoria categoria)
        {
            //Validar
            if (ModelState.IsValid)
            {
               _context.Categoria.Add(categoria);
                _context.SaveChanges();
                 return RedirectToAction("Index");
            }
            return View("Agregar",categoria);

        }

        [HttpGet]
        public ActionResult AgregarMultiples()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AgregarMultiples(string nombre, string descripcion)
        {

            nombre = Request.Form["NombreCategoria"];
            descripcion = Request.Form["DescripcionCategoria"];

            var listaNombre = nombre.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();

            var listaDescripcion = descripcion.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();

            
            //Crear Objeto
            List<Categoria> propCategoria = new List<Categoria>();

            for (int i = 0; i < listaNombre.Count; i++)
            {
                   propCategoria.Add(new Categoria
                {
                    NombreCategoria = listaNombre[i],
                    DescripcionCategoria = listaDescripcion[i]
                });
            }

            _context.Categoria.AddRange(propCategoria);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
      
    }
}
