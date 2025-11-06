using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Practica7.Models
{
    public class Producto
    {

        [Key]
        public int ProductoId { get; set; }


        [ForeignKey("Categoria")]
        public int CategoriaId { get; set; }

        public Categoria Categoria { get; set; }

        [ForeignKey("Proveedor")]
        public int ProveedorId { get; set; }

        public Proveedor Proveedor { get; set; }

        public Stock Stock { get; set; }

        [Required]
        [MaxLength(120)]
        public string NombreComercial { get; set; }

        [MaxLength(80)]
        public string? Presentacion { get; set; }    

        [Required]
        public decimal Precio { get; set; }
    }
}
