using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APP_CONCESIONARIA.Models
{
    [Table("Detalles_Venta")]
    public class DetalleVenta
    {
        [Key]
        public int IdDetalle { get; set; }

        [Required]
        [ForeignKey("Venta")]
        [Column("id_venta")]
        public int IdVenta { get; set; }
        public Venta Venta { get; set; } 

        [Required]
        [ForeignKey("Vendedor")]
        [Column("id_empleado")]
        public int IdEmpleado { get; set; }
        public Empleado Vendedor { get; set; } 

        [Required]
        [ForeignKey("MetodoPago")]
        [Column("id_metodo")]
        public int IdMetodo { get; set; }
        public MetodoPago MetodoPago { get; set; }

        [ForeignKey("Auto")]
        [Column("id_auto")]
        public int IdAuto { get; set; }
        public Auto Auto { get; set; }


        [Column("Numero_Transaccion")]
        [StringLength(100)]
        public string? NumeroTransaccion { get; set; }

        [StringLength(500)]
        public string? Observaciones { get; set; }

        [Required]
        [Column("Fecha_Entrega")]
        public DateTime? FechaEntrega { get; set; }

        public decimal Descuento { get; set; }

        [Required]
        public decimal Impuestos { get; set; }
    }
}
