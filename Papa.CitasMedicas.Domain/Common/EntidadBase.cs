using Papa.CitasMedicas.Domain.Events.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Domain.Common
{
    public class EntidadBase
    {
        public Guid Id { get; protected set; }
        public bool Estado { get; protected set; }
        public DateTime FechaCreacion { get; protected set; }
        public int UsuarioCreacion { get; protected set; }
        public DateTime? FechaActualizacion { get; protected set; }
        public int? UsuarioActualizacion { get; protected set; }

        private readonly List<IDomainEvent> _domainEvents = new();
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents;

        //Aagregar Eventos de Dominio
        public void AddDomainEvent(IDomainEvent domainEvent)
        {
            _domainEvents.Add(domainEvent);
        }

        //Limpiar las Entidades de los Eventos de Dominio
        public void RemoveDomainEvent()
        {
            _domainEvents.Clear();
        }

        protected EntidadBase()
        {
            Id = Guid.NewGuid();
            Estado = true;
            FechaCreacion = DateTime.UtcNow;
            UsuarioCreacion = 1;
        }

        public void Eliminar()
        {
            Estado = false;
            FechaActualizacion = DateTime.UtcNow;
            UsuarioActualizacion = 1;
        }

    }
}
