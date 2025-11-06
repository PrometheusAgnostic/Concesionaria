using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ACTIngenieriaInversa.Models;

public partial class Producto
{
    [Key]
    public int id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? nombre { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? descripcion { get; set; }

    [Column(TypeName = "decimal(10, 2)")]
    public decimal? precio { get; set; }

    public int? stock { get; set; }

    [InverseProperty("id_productoNavigation")]
    public virtual ICollection<Detalle_Venta> Detalle_Venta { get; set; } = new List<Detalle_Venta>();
}
