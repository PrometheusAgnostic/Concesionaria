using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using APP_CONCESIONARIA.Data;
using APP_CONCESIONARIA.Models;

namespace APP_CONCESIONARIA.Controllers
{
    public class StockController : Controller
    {
        private readonly ApplicationContextDB _context;

        public StockController(ApplicationContextDB context)
        {
            _context = context;
        }

        public ActionResult Index()
        {
            List<Stock> stocks = _context.Stocks.ToList();
            return View(stocks);
        }

        [HttpGet]
        public ActionResult AgregarStock()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public ActionResult AgregarStock(Stock stock)
        {
            if (ModelState.IsValid)
            {
                _context.Stocks.Add(stock);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("AgregarStock", stock);
        }

        [HttpGet]
        public ActionResult AgregarStocks()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AgregarStocks(string idAuto, string idSucursal, string cantidad, string ubicacion)
        {
            idAuto = Request.Form["IdAuto"];
            idSucursal = Request.Form["IdSucursal"];
            cantidad = Request.Form["Cantidad"];
            ubicacion = Request.Form["Ubicacion"];

            var listaIdAuto = idAuto.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaIdSucursal = idSucursal.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaCantidad = cantidad.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaUbicacion = ubicacion.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();

            List<Stock> lista = new List<Stock>();
            for (int i = 0; i < listaIdAuto.Count; i++)
            {
                lista.Add(new Stock
                {
                    IdAuto = int.Parse(listaIdAuto[i]),
                    IdSucursal = int.Parse(listaIdSucursal[i]),
                    Cantidad = int.Parse(listaCantidad[i]),
                    Ubicacion = listaUbicacion[i]
                });
            }

            _context.Stocks.AddRange(lista);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
