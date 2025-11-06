using System.ComponentModel.DataAnnotations.Schema;

namespace Practica6MVC.Models
{
    public class Articulo
    {
        public int ArticuloId { get; set; }

        public string NombreArticulo { get; set; }
        public string DetalleArticulo { get; set; }
        public string DescripcionArticulo { get; set; }

        public DateTime FechaIngreso { get; set; }
        public decimal PrecioArticulo { get; set; }
        public int CantidadInventario { get; set; }

        [ForeignKey("Categoria")]
        public int CategoriaId { get; set; }
        public Categoria Categoria { get; set; }

        public List<ArticuloEtiquetas> ArticuloEtiquetas { get; set; }
    }
}
