



using Microsoft.EntityFrameworkCore;

namespace GestionEscolar
{
    public class EscuelaContext : DbContext
    {
        public DbSet<Estudiante> Estudiantes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            
            optionsBuilder.UseSqlServer("Server=localhost;Database=EscuelaDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}