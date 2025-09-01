using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
        }

        //Mapeos
         public DbSet<Biblioteca.Models.Libro> Libros { get; set; }
         public DbSet<Biblioteca.Models.Autor> Autores { get; set; }
         public DbSet<Biblioteca.Models.Categoria> Categorias { get; set; }
    }
}
