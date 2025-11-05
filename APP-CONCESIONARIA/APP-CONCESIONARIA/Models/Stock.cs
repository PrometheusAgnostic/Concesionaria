using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APP_CONCESIONARIA.Models
{
    [Table("Stocks")]
    public class Stock
    {

        [Key]


        public int IdStock { get; set; }

        [Required]
        [ForeignKey("Auto")]
        [Column("id_auto")]
        public int IdAuto { get; set; }
        public Auto Auto { get; set; }

        [Required]
        [ForeignKey("Sucursal")]
        [Column("id_sucursal")]
        public int IdSucursal { get; set; }
        public Sucursal Sucursal { get; set; }

        [Range(0, int.MaxValue)]
        public int Cantidad { get; set; }

        [StringLength(100)]
        public string Ubicacion { get; set; }

        [Column("Fecha_Ingreso")]
        public DateTime FechaIngreso { get; set; }

        [Column("Ultima_Actualizacion")]
        public DateTime UltimaActualizacion { get; set; }

        public List<MovimientoStock> Movimientos { get; set; }
    }
}
