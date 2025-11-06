namespace Practica6MVC.Models
{
    public class Etiqueta
    {
        public int EtiquetaId { get; set; }
        public string NombreEtiqueta { get; set; }
        public DateTime FechaCreacion { get; set; }

        public List<ArticuloEtiquetas> ArticuloEtiquetas { get; set; }
    }
}
