using Microsoft.EntityFrameworkCore;
using SistemaEscolar.Models;

namespace SistemaEscolar.Data
{
    public class ApplicationContextEscuela : DbContext
    {
        public ApplicationContextEscuela(DbContextOptions<ApplicationContextEscuela> options)
            : base(options)
        {
        }

       public DbSet<Estudiante> Estudiantes { get; set; }

        public DbSet<Materia> Materias { get; set; }

        public DbSet<Profesor> Profesores { get; set; }
    }
}
