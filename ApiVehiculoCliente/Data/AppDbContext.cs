using Microsoft.EntityFrameworkCore;
using ApiVehiculoCliente.Models;

namespace ApiVehiculoCliente.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Vehiculo> Vehiculos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
    }
}
