using SistemaParqueaderos.Models;
using Microsoft.EntityFrameworkCore;

namespace SistemaParqueaderos.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Vehiculo> Vehiculos { get; set; }
    }
}
