using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APP_CONCESIONARIA.Models
{
    [Table("Metodos_Pago")]
    public class MetodoPago
    {
        [Key]
        public int IdMetodo { get; set; }

        [Required]
        [StringLength(50)]
        public string Tipo { get; set; }

        [StringLength(200)]
        public string? Descripcion { get; set; }

        public List<DetalleVenta> DetallesVenta { get; set; }


    }
}
