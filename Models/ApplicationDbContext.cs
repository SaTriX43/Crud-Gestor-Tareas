using Microsoft.EntityFrameworkCore;


namespace GestorTareaPersonales.Models
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Tareas> Tareas { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    }
}
