using Microsoft.EntityFrameworkCore;


namespace MiproyectoMVC.Data
{

    //Clase para gestionar el ORM y la base de datos
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

      //  public DbSet<Cancion> canciones { get; set; }
    }
}
