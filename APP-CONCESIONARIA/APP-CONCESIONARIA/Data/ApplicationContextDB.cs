using APP_CONCESIONARIA.Models;
using Microsoft.EntityFrameworkCore;

namespace APP_CONCESIONARIA.Data
{
    public class ApplicationContextDB : DbContext
    {

        public ApplicationContextDB(DbContextOptions<ApplicationContextDB> options) : base(options)
        {

        }

        public DbSet<Sucursal> Sucursales { get; set; }
        public DbSet<Stock> Stocks { get; set; }
        public DbSet<MovimientoStock> MovimientoStocks { get; set; }
        public DbSet<Auto> Autos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<DetalleVenta> DetalleVentas { get; set; }
        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<MetodoPago> MetodoPagos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Configuraciones adicionales si es necesario
            modelBuilder.Entity<Empleado>()
                .HasIndex(e => e.Email)
                .IsUnique();

           modelBuilder.Entity<Auto>()
               .Property(a => a.Precio)
               .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Venta>()
              .Property(v => v.PrecioVenta)
              .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<Venta>()
                .Property(v => v.TotalFinal)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<DetalleVenta>()
                .Property(dv => dv.Impuestos)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<DetalleVenta>()
                .Property(dv => dv.Descuento)
                .HasColumnType("decimal(18,2)");
        }

        

    }
}