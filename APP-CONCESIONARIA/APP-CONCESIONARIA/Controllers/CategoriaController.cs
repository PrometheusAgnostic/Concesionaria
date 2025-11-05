using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using APP_CONCESIONARIA.Data;
using APP_CONCESIONARIA.Models;

namespace APP_CONCESIONARIA.Controllers
{
    public class CategoriaController : Controller
    {
        private readonly ApplicationContextDB _context;

        public CategoriaController(ApplicationContextDB context)
        {
            _context = context;
        }

        public ActionResult Index()
        {
            List<Categoria> categorias = _context.Categorias.ToList();
            return View(categorias);
        }

        [HttpGet]
        public ActionResult AgregarCategoria()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public ActionResult AgregarCategoria(Categoria categoria)
        {
            if (ModelState.IsValid)
            {
                _context.Categorias.Add(categoria);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("AgregarCategoria", categoria);
        }

        [HttpGet]
        public ActionResult AgregarCategorias()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AgregarCategorias(string nombreCategoria, string descripcion)
        {
            nombreCategoria = Request.Form["NombreCategoria"];
            descripcion = Request.Form["Descripcion"];

            var listaNombre = nombreCategoria.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaDescripcion = descripcion.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();

            List<Categoria> lista = new List<Categoria>();
            for (int i = 0; i < listaNombre.Count; i++)
            {
                lista.Add(new Categoria
                {
                    NombreCategoria = listaNombre[i],
                    Descripcion = listaDescripcion[i]
                });
            }

            _context.Categorias.AddRange(lista);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}