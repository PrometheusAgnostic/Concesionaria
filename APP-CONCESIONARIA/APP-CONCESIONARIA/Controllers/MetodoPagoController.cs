using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using APP_CONCESIONARIA.Data;
using APP_CONCESIONARIA.Models;

namespace APP_CONCESIONARIA.Controllers
{
    public class MetodoPagoController : Controller
    {
        private readonly ApplicationContextDB _context;

        public MetodoPagoController(ApplicationContextDB context)
        {
            _context = context;
        }

        public ActionResult Index()
        {
            List<MetodoPago> metodos = _context.MetodoPagos.ToList();
            return View(metodos);
        }

        [HttpGet]
        public ActionResult AgregarMetodoPago()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public ActionResult AgregarMetodoPago(MetodoPago metodoPago)
        {
            if (ModelState.IsValid)
            {
                _context.MetodoPagos.Add(metodoPago);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("AgregarMetodoPago", metodoPago);
        }

        [HttpGet]
        public ActionResult AgregarMetodosPago()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AgregarMetodosPago(string tipo, string descripcion)
        {
            tipo = Request.Form["Tipo"];
            descripcion = Request.Form["Descripcion"];

            var listaTipo = tipo.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaDescripcion = descripcion.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();

            List<MetodoPago> lista = new List<MetodoPago>();
            for (int i = 0; i < listaTipo.Count; i++)
            {
                lista.Add(new MetodoPago
                {
                    Tipo = listaTipo[i],
                    Descripcion = listaDescripcion[i]
                });
            }

            _context.MetodoPagos.AddRange(lista);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
