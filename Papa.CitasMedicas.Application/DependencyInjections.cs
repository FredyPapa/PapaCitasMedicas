using Microsoft.Extensions.DependencyInjection;
using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Services.CQRS;
using Papa.CitasMedicas.Application.Features.Users.Create;
using Papa.CitasMedicas.Domain.Events;
using Papa.CitasMedicas.Domain.Events.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application
{
    public static class DependencyInjections
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IDispatcher, Dispatcher>();

            services.Scan(scan => scan
                .FromAssemblies(typeof(IDispatcher).Assembly)

                .AddClasses(classes => classes.AssignableTo(typeof(ICommandHandler<,>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime()

                .AddClasses(classes => classes.AssignableTo(typeof(ICommandHandler<>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime()

                .AddClasses(classes => classes.AssignableTo(typeof(IQueryHandler<,>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime()

                .AddClasses(classes => classes.AssignableTo(typeof(IValidator<>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime()

                .AddClasses(classes => classes.AssignableTo(typeof(IPipelineBehavior<,>)))
                .AsImplementedInterfaces()
                .WithScopedLifetime()
            );

            services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            services.AddScoped<IDomainEventHandler<CreatePacienteDomainEvent>, CreateUserEventHandler>();

            return services;
        }
    }
}
