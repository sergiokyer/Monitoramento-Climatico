using Microsoft.EntityFrameworkCore;
using DashboardClima.Api.Models;

namespace DashboardClima.Api.Data
{
    public class ClimaContext : DbContext
    {
        public ClimaContext(DbContextOptions<ClimaContext> options) : base(options) { }

        public DbSet<RegistroClimatico> Registros { get; set; }
    }
}