using Abarrotes_App.Models;
using Microsoft.EntityFrameworkCore;

namespace Abarrotes_App.Data
{
    public class ApplicationContextAbarrote : DbContext
    {

        public ApplicationContextAbarrote(DbContextOptions<ApplicationContextAbarrote> options)
            : base(options)
        {
        }

      public DbSet<RubroTienda> rubroTiendas { get; set; }
      
    }
}
