using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APP_CONCESIONARIA.Models
{
    [Table("MovimientoStock")]
    public class MovimientoStock
    {
        [Key]
        public int IdMovimiento { get; set; }

        [Required]
        [ForeignKey("IdStock")]
        [Column("id_stock")]
        public int IdStock { get; set; }
        public Stock Stock { get; set; }

        [Required]
        [Column("Fecha_Movimiento")]
        public DateTime FechaMovimiento { get; set; }

        [Required]
        [Column("Tipo_Movimiento")]
        [StringLength(20)]
        public string TipoMovimiento { get; set; } // Entrada / Salida / Venta

        [Required]
        [Range(1, int.MaxValue)]
        public int Cantidad { get; set; }
       

    }
}
