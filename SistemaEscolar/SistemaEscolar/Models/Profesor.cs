using System.ComponentModel.DataAnnotations;

namespace SistemaEscolar.Models
{
    public class Profesor
    {

        [Key]
        public int Id_Profesor { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Especialidad { get; set; }

        public string Email { get; set; }
    }
}
