using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using APP_CONCESIONARIA.Data;
using APP_CONCESIONARIA.Models;

namespace APP_CONCESIONARIA.Controllers
{
    public class SucursalController : Controller
    {
        private readonly ApplicationContextDB _context;

        public SucursalController(ApplicationContextDB context)
        {
            _context = context;
        }

        public ActionResult Index()
        {
            List<Sucursal> sucursales = _context.Sucursales.ToList();
            return View(sucursales);
        }

        [HttpGet]
        public ActionResult AgregarSucursal()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public ActionResult AgregarSucursal(Sucursal sucursal)
        {
            if (ModelState.IsValid)
            {
                _context.Sucursales.Add(sucursal);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("AgregarSucursal", sucursal);
        }

        [HttpGet]
        public ActionResult AgregarSucursales()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AgregarSucursales(string nombre, string direccion, string telefono, string ciudad, string activa, string horario)
        {
            nombre = Request.Form["NombreSucursal"];
            direccion = Request.Form["Direccion"];
            telefono = Request.Form["Telefono"];
            ciudad = Request.Form["Ciudad"];
            activa = Request.Form["Activa"];
            horario = Request.Form["HorarioAtencion"];

            var listaNombre = nombre.Split(new[] { "," }, System.StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaDireccion = direccion.Split(new[] { "," }, System.StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaTelefono = telefono.Split(new[] { "," }, System.StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaCiudad = ciudad.Split(new[] { "," }, System.StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaActiva = activa.Split(new[] { "," }, System.StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaHorario = horario.Split(new[] { "," }, System.StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();

            List<Sucursal> lista = new List<Sucursal>();
            for (int i = 0; i < listaNombre.Count; i++)
            {
                lista.Add(new Sucursal
                {
                    NombreSucursal = listaNombre[i],
                    Direccion = listaDireccion[i],
                    Telefono = listaTelefono[i],
                    Ciudad = listaCiudad[i],
                    Activa = int.Parse(listaActiva[i]),
                    HorarioAtencion = listaHorario[i]
                });
            }

            _context.Sucursales.AddRange(lista);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}