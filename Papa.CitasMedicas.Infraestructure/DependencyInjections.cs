using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Auth;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Infraestructure.Adapters.Repositories;
using Papa.CitasMedicas.Infraestructure.Adapters.Services.Auth;
using Papa.CitasMedicas.Infraestructure.Configurations.Authentication.Context;
using Papa.CitasMedicas.Infraestructure.Configurations.Persistence.Context;
using Papa.CitasMedicas.Infraestructure.Services;
using System;
using System.Collections.Generic;
using System.Text;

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
            services.AddDbContext<AuthDbContext>(options =>
            {
                options.UseNpgsql(configuration.GetConnectionString("DbCitasMedicas"));
            });

            services.Scan(p => p
                .FromAssembliesOf(typeof(IPacienteRepository), typeof(UnitOfWork), typeof(AuthService))
                .AddClasses(cls => cls.Where(p => p.Name.EndsWith("Repository") || p.Name.EndsWith("UnitOfWork") || p.Name.EndsWith("Service")))
                .UsingRegistrationStrategy(Scrutor.RegistrationStrategy.Skip)
                .AsImplementedInterfaces()
                .WithScopedLifetime());

            /*
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            //
            services.AddScoped<IPacienteRepository, PacienteRepository>();
            services.AddScoped<IEspecialidadRepository, EspecialidadRepository>();
            services.AddScoped<IMedicoRepository, MedicoRepository>();
            services.AddScoped<IHorarioAtencionRepository, HorarioAtencionRepository>();
            services.AddScoped<ICitaRepository, CitaRepository>();
            services.AddScoped<IPagoRepository, PagoRepository>();
            //
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IAuthService, AuthService>();
            */
            //
            services.AddScoped<DomainEventDispatcher>();

            return services;
        }

    }
}
