using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using APP_CONCESIONARIA.Data;
using APP_CONCESIONARIA.Models;

namespace APP_CONCESIONARIA.Controllers
{
    public class DetalleVentaController : Controller
    {
        private readonly ApplicationContextDB _context;

        public DetalleVentaController(ApplicationContextDB context)
        {
            _context = context;
        }

        public ActionResult Index()
        {
            List<DetalleVenta> detalles = _context.DetalleVentas.ToList();
            return View(detalles);
        }

        [HttpGet]
        public ActionResult AgregarDetalleVenta()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public ActionResult AgregarDetalleVenta(DetalleVenta detalle)
        {
            if (ModelState.IsValid)
            {
                _context.DetalleVentas.Add(detalle);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("AgregarDetalleVenta", detalle);
        }

        [HttpGet]
        public ActionResult AgregarDetallesVenta()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AgregarDetallesVenta(string idVenta, string idEmpleado, string idMetodo, string idAuto, string numeroTransaccion, string observaciones, string fechaEntrega, string descuento, string impuestos)
        {
            idVenta = Request.Form["IdVenta"];
            idEmpleado = Request.Form["IdEmpleado"];
            idMetodo = Request.Form["IdMetodo"];
            idAuto = Request.Form["IdAuto"];
            numeroTransaccion = Request.Form["NumeroTransaccion"];
            observaciones = Request.Form["Observaciones"];
            fechaEntrega = Request.Form["FechaEntrega"];
            descuento = Request.Form["Descuento"];
            impuestos = Request.Form["Impuestos"];

            var listaIdVenta = idVenta.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaIdEmpleado = idEmpleado.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaIdMetodo = idMetodo.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaIdAuto = idAuto.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaNumTrans = numeroTransaccion.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaObs = observaciones.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaFecha = fechaEntrega.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaDescuento = descuento.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaImpuestos = impuestos.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();

            List<DetalleVenta> lista = new List<DetalleVenta>();
            for (int i = 0; i < listaIdVenta.Count; i++)
            {
                lista.Add(new DetalleVenta
                {
                    IdVenta = int.Parse(listaIdVenta[i]),
                    IdEmpleado = int.Parse(listaIdEmpleado[i]),
                    IdMetodo = int.Parse(listaIdMetodo[i]),
                    IdAuto = int.Parse(listaIdAuto[i]),
                    NumeroTransaccion = listaNumTrans[i],
                    Observaciones = listaObs[i],
                    FechaEntrega = DateTime.Parse(listaFecha[i]),
                    Descuento = decimal.Parse(listaDescuento[i]),
                    Impuestos = decimal.Parse(listaImpuestos[i])
                });
            }

            _context.DetalleVentas.AddRange(lista);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}