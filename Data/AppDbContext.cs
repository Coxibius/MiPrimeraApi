using Microsoft.EntityFrameworkCore;
using MiPrimeraApi.Models; // Ojo con este nombre

namespace MiPrimeraApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Aquí irán tus tablas. Por ejemplo, creemos una de prueba "Producto"
        public DbSet<Producto> Productos { get; set; }
    }
}