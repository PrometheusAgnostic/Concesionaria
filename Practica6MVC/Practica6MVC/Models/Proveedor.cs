using System.ComponentModel.DataAnnotations;

namespace Practica6MVC.Models
{
    public class Proveedor
    {

        [Key]
        public int IdProv { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }

        public List<Producto> Productos { get; set; }

    }
}
