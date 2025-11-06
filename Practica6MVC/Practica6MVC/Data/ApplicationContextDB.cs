using Microsoft.EntityFrameworkCore;
using Practica6MVC.Models;

namespace Practica6MVC.Data
{
    public class ApplicationContextDB : DbContext
    {

      public ApplicationContextDB(DbContextOptions options) : base(options)
        {
        }  

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<DetalleCliente> DetallesCliente { get; set; }

        public DbSet<Producto> Productos { get; set; }

        public DbSet<Proveedor> Proveedores { get; set; }

        public DbSet<Articulo> Articulos { get; set; }

        public DbSet<Etiqueta> Etiquetas { get; set; }

        public DbSet<Categoria> Categoria { get; set; }

        public DbSet<ArticuloEtiquetas> ArticuloEtiquetas { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Articulo>()
                .Property(a => a.PrecioArticulo)
                .HasColumnType("decimal(18,2)")
                .HasPrecision(18, 2);

            //Primarias compuestas
            modelBuilder.Entity<ArticuloEtiquetas>()
                .HasKey(at => new { at.ArticuloId_fk, at.EtiquetaId_fk });

        }

    }
}
