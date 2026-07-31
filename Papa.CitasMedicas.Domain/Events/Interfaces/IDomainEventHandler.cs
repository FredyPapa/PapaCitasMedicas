using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Domain.Events.Interfaces
{
    public interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
    {
        Task HandlerAsync(TEvent domainEvent);
    }
}
