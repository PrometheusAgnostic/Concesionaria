using System.ComponentModel.DataAnnotations;

namespace SistemaEscolar.Models
{
    public class Estudiante
    {

        [Key]
        public int Id_Estudiante { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public int Edad { get; set; }
    }
}
