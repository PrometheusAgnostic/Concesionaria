using System.ComponentModel.DataAnnotations.Schema;

namespace Practica6MVC.Models
{
    public class Producto
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public double Precio { get; set; }

        [ForeignKey("Proveedor")]
        public int IdProv { get; set; }
        public Proveedor Proveedor { get; set; }

        [ForeignKey("Cliente")]
        public int? ClienteId { get; set; } 
        public Cliente Cliente { get; set; }  
    }
}
