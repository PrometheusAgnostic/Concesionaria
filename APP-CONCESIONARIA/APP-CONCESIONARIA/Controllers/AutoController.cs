using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using APP_CONCESIONARIA.Data;
using APP_CONCESIONARIA.Models;

namespace APP_CONCESIONARIA.Controllers
{
    public class AutoController : Controller
    {
        private readonly ApplicationContextDB _context;

        public AutoController(ApplicationContextDB context)
        {
            _context = context;
        }

        public ActionResult Index()
        {
            List<Auto> autos = _context.Autos.ToList();
            return View(autos);
        }

        [HttpGet]
        public ActionResult AgregarAuto()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public ActionResult AgregarAuto(Auto auto)
        {
            if (ModelState.IsValid)
            {
                _context.Autos.Add(auto);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("AgregarAuto", auto);
        }

        [HttpGet]
        public ActionResult AgregarAutos()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AgregarAutos(string idCategoria, string marca, string modelo, string año, string precio)
        {
            idCategoria = Request.Form["IdCategoria"];
            marca = Request.Form["Marca"];
            modelo = Request.Form["Modelo"];
            año = Request.Form["Año"];
            precio = Request.Form["Precio"];

            var listaIdCategoria = idCategoria.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaMarca = marca.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaModelo = modelo.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaAño = año.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaPrecio = precio.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();

            List<Auto> lista = new List<Auto>();
            for (int i = 0; i < listaMarca.Count; i++)
            {
                lista.Add(new Auto
                {
                    IdCategoria = int.Parse(listaIdCategoria[i]),
                    Marca = listaMarca[i],
                    Modelo = listaModelo[i],
                    Año = int.Parse(listaAño[i]),
                    Precio = decimal.Parse(listaPrecio[i])
                });
            }

            _context.Autos.AddRange(lista);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}