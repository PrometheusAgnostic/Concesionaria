using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APP_CONCESIONARIA.Models
{
    [Table("Sucursales")]
    public class Sucursal
    {
        [Key]
        public int IdSucursal { get; set; }

        [Required]
        [Column("Nombre_Sucursal")]
        [StringLength(100)]
        public string NombreSucursal { get; set; } 

        [Required]
        [StringLength(200)]
        public string Direccion { get; set; } 

        [Required]
        [StringLength(10)]
        [RegularExpression(@"^\d{10}$")]
        [Phone]
        public string Telefono { get; set; } 

        [Required]
        [StringLength(100)]
        public string Ciudad { get; set; } 

        [Required]
        [Range(0, 1)]
        public int Activa { get; set; } // 1 = Activa, 0 = Inactiva

        [StringLength(100)]
        [Column("Horario_Atencion")]
        public string? HorarioAtencion { get; set; }

        public List<Stock> Stocks { get; set; }

        public List<Venta> Ventas { get; set; }
    }
}
