using System.ComponentModel.DataAnnotations;

namespace Actividad4MVC.Models
{
    public class Clientes_Regionales
    {
        [Key]
        public int IdCliente { get; set; }
        public string Nombre { get; set; }
    }
}
