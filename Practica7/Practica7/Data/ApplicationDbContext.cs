using Microsoft.EntityFrameworkCore;
using Practica7.Models;

namespace Practica7.Data
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
      
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Stock> Stocks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           modelBuilder.Entity<Producto>()
                .Property (p => p.Precio)
                .HasColumnType("decimal(18,2)")
                .HasPrecision(18, 2);

        }
    }
}  
