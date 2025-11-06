using System.ComponentModel.DataAnnotations;

namespace Practica7.Models
{
    public class Categoria
    {

        [Key]
        public int CategoriaId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nombre { get; set; }

        [MaxLength(250)]
        public string Descripcion { get; set; }

        public List<Producto> Productos { get; set; }

    }
}
