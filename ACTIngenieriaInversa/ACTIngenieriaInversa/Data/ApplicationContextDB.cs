using System;
using System.Collections.Generic;
using ACTIngenieriaInversa.Models;
using Microsoft.EntityFrameworkCore;

namespace ACTIngenieriaInversa.Data;

public partial class ApplicationContextDB : DbContext
{
    public ApplicationContextDB()
    {
    }

    public ApplicationContextDB(DbContextOptions<ApplicationContextDB> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Detalle_Venta> Detalle_Ventas { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Proveedore> Proveedores { get; set; }

    public virtual DbSet<Venta> Ventas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-UOBF50E\\SQLEXPRESS; Database=TiendaBD; Integrated Security=True; Trust Server Certificate=True; MultipleActiveResultSets=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PK__Clientes__3213E83FFAB01B9A");

            entity.Property(e => e.id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Detalle_Venta>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PK__Detalle___3213E83F466F8198");

            entity.Property(e => e.id).ValueGeneratedNever();

            entity.HasOne(d => d.id_productoNavigation).WithMany(p => p.Detalle_Venta).HasConstraintName("FK__Detalle_V__id_pr__3F466844");

            entity.HasOne(d => d.id_ventaNavigation).WithMany(p => p.Detalle_Venta).HasConstraintName("FK__Detalle_V__id_ve__3E52440B");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PK__Producto__3213E83F77B7911D");

            entity.Property(e => e.id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Proveedore>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PK__Proveedo__3213E83FDD033159");

            entity.Property(e => e.id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PK__Ventas__3213E83FF9250274");

            entity.Property(e => e.id).ValueGeneratedNever();

            entity.HasOne(d => d.id_clienteNavigation).WithMany(p => p.Venta).HasConstraintName("FK__Ventas__id_clien__3B75D760");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
