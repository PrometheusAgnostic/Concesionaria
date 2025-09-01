using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ACTIngenieriaInversa.Models;

public partial class Venta
{
    [Key]
    public int id { get; set; }

    public int? id_cliente { get; set; }

    public DateOnly? fecha { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? total { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? metodo_pago { get; set; }

    [InverseProperty("id_ventaNavigation")]
    public virtual ICollection<Detalle_Venta> Detalle_Venta { get; set; } = new List<Detalle_Venta>();

    [ForeignKey("id_cliente")]
    [InverseProperty("Venta")]
    public virtual Cliente? id_clienteNavigation { get; set; }
}
