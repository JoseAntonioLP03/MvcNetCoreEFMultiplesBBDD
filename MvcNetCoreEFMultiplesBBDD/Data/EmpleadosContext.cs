using Microsoft.EntityFrameworkCore;
using MvcNetCoreEFMultiplesBBDD.Models;
using System.Numerics;

namespace MvcNetCoreEFMultiplesBBDD.Data
{
    public class EmpleadosContext : DbContext
    {
        public EmpleadosContext(DbContextOptions<EmpleadosContext> options) : base(options) { }

        public DbSet<EmpleadosModel> Empleados { get; set; }
        public DbSet<MvcNetCoreEFMultiplesBBDD.Models.Empleado> Empleado { get; set; } = default!;
    }
}
