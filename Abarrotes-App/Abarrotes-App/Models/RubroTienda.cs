using System.ComponentModel.DataAnnotations;

namespace Abarrotes_App.Models
{
    public class RubroTienda
    {

        [Key]
        public int IdRubroTienda { get; set; }

        [Required, StringLength(100)]
        public string NombreRubro { get; set; }

        [Required, StringLength(200)]
        public string? DetalleRubro { get; set; }
    }
}
