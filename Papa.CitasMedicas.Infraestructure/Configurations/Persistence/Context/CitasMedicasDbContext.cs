using Microsoft.EntityFrameworkCore;
using Papa.CitasMedicas.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace Papa.CitasMedicas.Infraestructure.Configurations.Persistence.Context
{
    public class CitasMedicasDbContext(DbContextOptions<CitasMedicasDbContext> options) : DbContext(options)
    {
        //DbSets
        public DbSet<Cita> citas { get; set; }
        public DbSet<Especialidad> especialidades { get; set; }
        public DbSet<HorarioAtencion> horarioAtenciones { get; set; }
        public DbSet<Medico> medicos { get; set; }
        public DbSet<Paciente> pacientes { get; set; }
        public DbSet<Pago> pagos { get; set; }

 
        //Para aplicar las configuraciones en las tablas a crear
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("citasmedicas");
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CitasMedicasDbContext).Assembly);
        }
    }
}
