using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ACTIngenieriaInversa.Models;

public partial class Detalle_Venta
{
    [Key]
    public int id { get; set; }

    public int? id_venta { get; set; }

    public int? id_producto { get; set; }

    public int? cantidad { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? subtotal { get; set; }

    [ForeignKey("id_producto")]
    [InverseProperty("Detalle_Venta")]
    public virtual Producto? id_productoNavigation { get; set; }

    [ForeignKey("id_venta")]
    [InverseProperty("Detalle_Venta")]
    public virtual Venta? id_ventaNavigation { get; set; }
}
