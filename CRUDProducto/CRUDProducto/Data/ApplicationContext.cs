using CRUDProducto.Models;
using Microsoft.EntityFrameworkCore;

namespace CRUDProducto.Data
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options)
        {

        }
        public DbSet<Producto> Productos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Producto>()
              .Property(a => a.Precio)
              .HasColumnType("decimal(18,2)")
              .HasPrecision(18, 2);
        }
    }
}
