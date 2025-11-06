using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;

namespace Practica6MVC.Models
{
    public class ArticuloEtiquetas
    {
        [ForeignKey("Articulos")]
        public int ArticuloId_fk { get; set; }
        public Articulo Articulos { get; set; }

        [ForeignKey("Etiquetas")]
        public int EtiquetaId_fk { get; set; }
        public Etiqueta Etiquetas { get; set; }
    }
}
