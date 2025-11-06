using System.ComponentModel.DataAnnotations;

namespace CRUDProducto.Models
{
    public class Producto
    {
        [Key]
        public int IdProducto { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        [Range(0.01, double.MaxValue, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "La existencia es obligatoria")]
        [Range(0, int.MaxValue, ErrorMessage = "La existencia no puede ser negativa")]
        public int Existencia { get; set; }
        public string? Descripcion { get; set; }
    }
}
