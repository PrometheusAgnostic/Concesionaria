using System.ComponentModel.DataAnnotations.Schema;

namespace Practica6MVC.Models
{
    public class Cliente
    {
        public int ClienteId { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public DetalleCliente DetalleCliente { get; set; }
        public List<Producto> Productos { get; set; }

    }
}
