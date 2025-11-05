using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APP_CONCESIONARIA.Models
{
    [Table("Clientes")]
    public class Cliente
    {
        [Key]
        public int IdCliente { get; set; }

        [Required]
        [Column("Nombre_Cliente")]
        [StringLength(100)]
        public string NombreCliente { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; }

        [Required]
        [RegularExpression(@"^\d{10}$")]
        [Phone]
        public string Telefono { get; set; } 

        public List<Venta> Ventas { get; set; }
    }
}
