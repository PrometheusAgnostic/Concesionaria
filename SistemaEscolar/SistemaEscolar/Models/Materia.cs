using System.ComponentModel.DataAnnotations;

namespace SistemaEscolar.Models
{
    public class Materia
    {
        [Key]
        public int Id_Materia { get; set; }
        public string Nombre { get; set; }
        public int Creditos { get; set; }
    }
}
