using System.ComponentModel.DataAnnotations;

namespace Practica6MVC.Models
{
    public class Categoria
    {
        public int CategoriaId { get; set; }    


        [Required(ErrorMessage = "El nombre de la Categoria es requerido")]
        [Display]
        public string NombreCategoria { get; set; }


        [Required(ErrorMessage = "La descripcion de la Categoria es requerida")]
        [Display]
        public string DescripcionCategoria { get; set; }

    }
}
