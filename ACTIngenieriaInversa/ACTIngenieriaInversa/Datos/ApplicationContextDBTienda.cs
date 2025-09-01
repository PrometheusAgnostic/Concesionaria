using ACTIngenieriaInversa.Models;
using Microsoft.EntityFrameworkCore;

namespace ACTIngenieriaInversa.Datos
{
    public class ApplicationContextDBTienda : DbContext
    {
        public ApplicationContextDBTienda(DbContextOptions options) :base(options) { 
        
        }

        public DbSet<Categoria> Categorias { get; set; }
        
    }
}
