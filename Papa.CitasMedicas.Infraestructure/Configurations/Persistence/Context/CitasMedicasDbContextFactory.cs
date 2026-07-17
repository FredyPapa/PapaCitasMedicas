using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Papa.CitasMedicas.Infraestructure.Configurations.Persistence.Context;
using System;

namespace Papa.CitasMedicas.Infraestructure.Configurations.Persistence.Context
{
    public class CitasMedicasDbContextFactory : IDesignTimeDbContextFactory<CitasMedicasDbContext>
    {
        public CitasMedicasDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<CitasMedicasDbContext>();
            
            // Usamos la cadena de conexión de desarrollo para las migraciones
            optionsBuilder.UseNpgsql("Host=localhost;Port=1600;Database=dbcitasmedicas;Username=admin;Password=Password2026");

            return new CitasMedicasDbContext(optionsBuilder.Options);
        }
    }
}
