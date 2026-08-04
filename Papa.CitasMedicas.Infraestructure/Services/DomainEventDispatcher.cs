using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Domain.Events.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Infraestructure.Services
{
    public class DomainEventDispatcher
    {
        private readonly IServiceProvider _serviceProvider;

        public DomainEventDispatcher(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task<Result> DispatcherEventAsync(DbContext context)
        {
            //Obtenemos las entidades que tienen eventos de dominio
            var entities = context.ChangeTracker
                .Entries<EntidadBase>()
                .Where(p => p.Entity.DomainEvents.Any())
                .ToList();

            //Obtenemos los eventos de dominio de las entidades
            var events = entities.SelectMany(p => p.Entity.DomainEvents).ToList();

            //Limpiamos los eventos de dominio de las entidades
            entities.ForEach(e => e.Entity.RemoveDomainEvent());

            foreach (var e in events)
            {
                var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(e.GetType());
                var handlers = _serviceProvider.GetServices(handlerType);
                foreach (var handler in handlers)
                {
                    var method = handlerType.GetMethod("HandlerAsync");
                    var result = await (Task<Result>)method!.Invoke(handler, new object[] { e })!;

                    if (result.IsFailure)
                    {
                        return result;
                    }
                }
            }

            return Result.Success();

        }
    }
}
