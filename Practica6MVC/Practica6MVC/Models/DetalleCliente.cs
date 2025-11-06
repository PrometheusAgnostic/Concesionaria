using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Practica6MVC.Models
{
    public class DetalleCliente
    {

        [Key]
        public int DetalleClienteId { get; set; }
        public string MetodoContacto { get; set; }

        public string NotasCliente { get; set; }

        public DateTime FechaNacimiento { get; set; }

        public bool ClienteActivo { get; set; }

        [ForeignKey("Cliente")]
        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }
    }
}
