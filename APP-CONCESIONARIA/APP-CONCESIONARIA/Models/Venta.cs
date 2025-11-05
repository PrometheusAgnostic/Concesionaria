using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APP_CONCESIONARIA.Models
{
    [Table("Ventas")]
    public class Venta
    {
        [Key]
        public int IdVenta { get; set; }

        [Required]
        [ForeignKey("Cliente")]
        [Column("id_cliente")]
        public int IdCliente { get; set; }
        public Cliente Cliente { get; set; } 

        [Required]
        [ForeignKey("Sucursal")]
        [Column("id_sucursal")]
        public int IdSucursal { get; set; }
        public Sucursal Sucursal { get; set; }

        [Required]
        [Column("Fecha_Venta")]
        public DateTime FechaVenta { get; set; }

        [Required]
        [Column]
        [Range(0.01, 999999999.99)]
        public decimal PrecioVenta { get; set; }

        [Required]
        [Column("Estado_Pago")]
        [StringLength(20)]
        public string EstadoPago { get; set; }

        [Required]
        [Column("Total_Final")]
        [Range(0.01, 999999999.99)]
        public decimal TotalFinal { get; set; }


    }
}
