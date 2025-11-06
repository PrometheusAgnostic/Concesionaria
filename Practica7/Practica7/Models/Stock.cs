using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Practica7.Models
{
    public class Stock
    {

        [Key]
        public int StockId { get; set; }


        [ForeignKey("Producto")]
        public int ProductoId { get; set; }
        public Producto Producto { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Cantidad { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int PuntoDeReorden { get; set; }

        [MaxLength(60)]
        public string? Ubicacion { get; set; } 


        }
}
