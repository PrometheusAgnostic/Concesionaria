using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ACTIngenieriaInversa.Models;

public partial class Cliente
{
    [Key]
    public int id { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? nombre { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? direccion { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? telefono { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? email { get; set; }

    [InverseProperty("id_clienteNavigation")]
    public virtual ICollection<Venta> Venta { get; set; } = new List<Venta>();
}
