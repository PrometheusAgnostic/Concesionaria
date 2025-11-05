using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APP_CONCESIONARIA.Models
{
    [Table("Autos")]
    public class Auto
    {
        [Key]
        public int IdAuto { get; set; }

        [Required]
        [ForeignKey("Categoria")]
        [Column("id_categoria")]
        public int IdCategoria { get; set; }
        public Categoria Categoria { get; set; }

        [Required]
        [StringLength(50)]
        public string Marca { get; set; } 

        [Required]
        [StringLength(50)]
        public string Modelo { get; set; } 

        [Required]
        [Range(1900, 2100)]
        public int Año { get; set; }

        [Required]
        [Range(0.01, 999999999.99)]
        public decimal Precio { get; set; }
        public List<Stock> Stocks { get; set; }
    }
}