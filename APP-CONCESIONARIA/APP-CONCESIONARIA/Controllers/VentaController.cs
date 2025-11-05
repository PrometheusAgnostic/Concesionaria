using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using APP_CONCESIONARIA.Data;
using APP_CONCESIONARIA.Models;

namespace APP_CONCESIONARIA.Controllers
{
    public class VentaController : Controller
    {
        private readonly ApplicationContextDB _context;

        public VentaController(ApplicationContextDB context)
        {
            _context = context;
        }

        public ActionResult Index()
        {
            List<Venta> ventas = _context.Ventas.ToList();
            return View(ventas);
        }

        [HttpGet]
        public ActionResult AgregarVenta()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public ActionResult AgregarVenta(Venta venta)
        {
            if (ModelState.IsValid)
            {
                _context.Ventas.Add(venta);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("AgregarVenta", venta);
        }

        [HttpGet]
        public ActionResult AgregarVentas()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AgregarVentas(string idCliente, string idSucursal, string fechaVenta, string precioVenta, string estadoPago, string totalFinal)
        {
            idCliente = Request.Form["IdCliente"];
            idSucursal = Request.Form["IdSucursal"];
            fechaVenta = Request.Form["FechaVenta"];
            precioVenta = Request.Form["PrecioVenta"];
            estadoPago = Request.Form["EstadoPago"];
            totalFinal = Request.Form["TotalFinal"];

            var listaIdCliente = idCliente.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaIdSucursal = idSucursal.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaFecha = fechaVenta.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaPrecio = precioVenta.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaEstado = estadoPago.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaTotal = totalFinal.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();

            List<Venta> lista = new List<Venta>();
            for (int i = 0; i < listaIdCliente.Count; i++)
            {
                lista.Add(new Venta
                {
                    IdCliente = int.Parse(listaIdCliente[i]),
                    IdSucursal = int.Parse(listaIdSucursal[i]),
                    FechaVenta = DateTime.Parse(listaFecha[i]),
                    PrecioVenta = decimal.Parse(listaPrecio[i]),
                    EstadoPago = listaEstado[i],
                    TotalFinal = decimal.Parse(listaTotal[i])
                });
            }

            _context.Ventas.AddRange(lista);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}