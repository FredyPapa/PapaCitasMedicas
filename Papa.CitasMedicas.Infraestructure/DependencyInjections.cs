using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services;
using Papa.CitasMedicas.Infraestructure.Configurations.Persistence.Context;
using Papa.CitasMedicas.Infraestructure.Services;
using System;
using System.Collections.Generic;
using System.Text;

using Papa.CitasMedicas.Infraestructure.Adapters.Repositories;

namespace Papa.CitasMedicas.Infraestructure
{
    public static class DependencyInjections
    {
        public static IServiceCollection AddInfraestructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<CitasMedicasDbContext>(options =>
            {
                options.UseNpgsql(configuration.GetConnectionString("DbCitasMedicas"));
            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IPacienteRepository, PacienteRepository>();
            services.AddScoped<IEspecialidadRepository, EspecialidadRepository>();
            services.AddScoped<IMedicoRepository, MedicoRepository>();
            services.AddScoped<IHorarioAtencionRepository, HorarioAtencionRepository>();
            services.AddScoped<ICitaRepository, CitaRepository>();
            services.AddScoped<IPagoRepository, PagoRepository>();

            return services;
        }

    }
}
