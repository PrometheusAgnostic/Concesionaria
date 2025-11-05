using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APP_CONCESIONARIA.Models
{
    [Table("Categorias")]
    public class Categoria
    {
        [Key]
        public int IdCategoria { get; set; }

        [Required]
        [Column("Nombre_Categoria")]
        [StringLength(100)]
        public string NombreCategoria { get; set; }

        [Required]
        [StringLength(500)]
        public string Descripcion { get; set; } 

        public List<Auto> Autos { get; set; }
    }
}