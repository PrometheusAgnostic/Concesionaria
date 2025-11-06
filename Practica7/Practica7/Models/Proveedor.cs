using System.ComponentModel.DataAnnotations;

namespace Practica7.Models
{
    public class Proveedor
    {

        [Key]
        public int ProveedorId { get; set; }
       
        [Required]
        [MaxLength(120)]
        public string Nombre { get; set; }
       
      
        [MaxLength(20)]
        public string Telefono { get; set; }

        [MaxLength(120)]
        public string Email { get; set; }

        public List<Producto> Productos { get; set; }

    }
}
