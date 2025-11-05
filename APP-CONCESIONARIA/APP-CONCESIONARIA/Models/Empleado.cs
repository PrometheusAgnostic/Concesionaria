using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APP_CONCESIONARIA.Models
{
    [Table("Empleados")]
    public class Empleado
    {
        [Key]
        public int IdEmpleado { get; set; }

        [Required]
        [Column("Nombre_Empleado")]
        [StringLength(100)]
        public string NombreEmpleado { get; set; } 

        [Required]
        [StringLength(50)]
        public string Cargo { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [RegularExpression(@"^\d{10}$")]
        [Phone]
        public string? Telefono { get; set; }

        public List<DetalleVenta> DetallesVenta { get; set; }
    }
}
