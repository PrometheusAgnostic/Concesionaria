using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using APP_CONCESIONARIA.Data;
using APP_CONCESIONARIA.Models;

namespace APP_CONCESIONARIA.Controllers
{
    public class MovimientoStockController : Controller
    {
        //haciendo cambioooos
        private readonly ApplicationContextDB _context;

        public MovimientoStockController(ApplicationContextDB context)
        {
            _context = context;
        }

        public ActionResult Index()
        {
            List<MovimientoStock> movimientos = _context.MovimientoStocks.ToList();
            return View(movimientos);
        }

        [HttpGet]
        public ActionResult AgregarMovimientoStock()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public ActionResult AgregarMovimientoStock(MovimientoStock movimiento)
        {
            if (ModelState.IsValid)
            {
                _context.MovimientoStocks.Add(movimiento);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("AgregarMovimientoStock", movimiento);
        }

        [HttpGet]
        public ActionResult AgregarMovimientosStock()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AgregarMovimientosStock(string idStock, string fechaMovimiento, string tipoMovimiento, string cantidad)
        {
            idStock = Request.Form["IdStock"];
            fechaMovimiento = Request.Form["FechaMovimiento"];
            tipoMovimiento = Request.Form["TipoMovimiento"];
            cantidad = Request.Form["Cantidad"];

            var listaIdStock = idStock.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaFecha = fechaMovimiento.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaTipo = tipoMovimiento.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaCantidad = cantidad.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();

            List<MovimientoStock> lista = new List<MovimientoStock>();
            for (int i = 0; i < listaIdStock.Count; i++)
            {
                lista.Add(new MovimientoStock
                {
                    IdStock = int.Parse(listaIdStock[i]),
                    FechaMovimiento = DateTime.Parse(listaFecha[i]),
                    TipoMovimiento = listaTipo[i],
                    Cantidad = int.Parse(listaCantidad[i])
                });
            }

            _context.MovimientoStocks.AddRange(lista);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}