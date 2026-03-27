using Microsoft.EntityFrameworkCore;
using ExamenU2.Entities;

namespace ExamenU2.Database
{
    public class ExamenDbContext : DbContext
    {
        public ExamenDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<EmpleadoEntity> Empleados { get; set; }
        public DbSet<PlanillaEntity> Planillas { get; set; }
        public DbSet<DetallePlanillaEntity> DetallesPlanilla { get; set; }
    }
}