using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using APP_CONCESIONARIA.Data;
using APP_CONCESIONARIA.Models;

namespace APP_CONCESIONARIA.Controllers
{
    public class ClienteController : Controller
    {
        private readonly ApplicationContextDB _context;

        public ClienteController(ApplicationContextDB context)
        {
            _context = context;
        }

        public ActionResult Index()
        {
            List<Cliente> clientes = _context.Clientes.ToList();
            return View(clientes);
        }

        [HttpGet]
        public ActionResult AgregarCliente()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public ActionResult AgregarCliente(Cliente cliente)
        {
            if (ModelState.IsValid)
            {
                _context.Clientes.Add(cliente);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("AgregarCliente", cliente);
        }

        [HttpGet]
        public ActionResult AgregarClientes()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AgregarClientes(string nombreCliente, string email, string telefono)
        {
            nombreCliente = Request.Form["NombreCliente"];
            email = Request.Form["Email"];
            telefono = Request.Form["Telefono"];

            var listaNombre = nombreCliente.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaEmail = email.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaTelefono = telefono.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();

            List<Cliente> lista = new List<Cliente>();
            for (int i = 0; i < listaNombre.Count; i++)
            {
                lista.Add(new Cliente
                {
                    NombreCliente = listaNombre[i],
                    Email = listaEmail[i],
                    Telefono = listaTelefono[i]
                });
            }

            _context.Clientes.AddRange(lista);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}