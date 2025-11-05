using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using APP_CONCESIONARIA.Data;
using APP_CONCESIONARIA.Models;

namespace APP_CONCESIONARIA.Controllers
{
    public class EmpleadoController : Controller
    {
        private readonly ApplicationContextDB _context;

        public EmpleadoController(ApplicationContextDB context)
        {
            _context = context;
        }

        public ActionResult Index()
        {
            List<Empleado> empleados = _context.Empleados.ToList();
            return View(empleados);
        }

        [HttpGet]
        public ActionResult AgregarEmpleado()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public ActionResult AgregarEmpleado(Empleado empleado)
        {
            if (ModelState.IsValid)
            {
                _context.Empleados.Add(empleado);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View("AgregarEmpleado", empleado);
        }

        [HttpGet]
        public ActionResult AgregarEmpleados()
        {
            return View();
        }

        [HttpPost]
        public ActionResult AgregarEmpleados(string nombreEmpleado, string cargo, string email, string telefono)
        {
            nombreEmpleado = Request.Form["NombreEmpleado"];
            cargo = Request.Form["Cargo"];
            email = Request.Form["Email"];
            telefono = Request.Form["Telefono"];

            var listaNombre = nombreEmpleado.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaCargo = cargo.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaEmail = email.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();
            var listaTelefono = telefono.Split(new[] { "," }, StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()).ToList();

            List<Empleado> lista = new List<Empleado>();
            for (int i = 0; i < listaNombre.Count; i++)
            {
                lista.Add(new Empleado
                {
                    NombreEmpleado = listaNombre[i],
                    Cargo = listaCargo[i],
                    Email = listaEmail[i],
                    Telefono = listaTelefono[i]
                });
            }

            _context.Empleados.AddRange(lista);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}