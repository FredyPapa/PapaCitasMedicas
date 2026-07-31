using Papa.CitasMedicas.Domain.Events.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Papa.CitasMedicas.Domain.Events
{
    public class CreatePacienteDomainEvent : IDomainEvent
    {
        public Guid PacienteId { get; }
        public string FullName { get; } = string.Empty;
        public string UserName { get; }
        public string Role { get; }
        public string PasswordHash { get; }
        public string Email { get; }

        public Guid Id => Guid.NewGuid();
        public DateTime OcurredOn => DateTime.UtcNow;

        public CreatePacienteDomainEvent(Guid pacienteId, string fullName, string userName, string role, string password, string email)
        {
            PacienteId = pacienteId;
            FullName = fullName;
            UserName = userName;
            Role = role;
            PasswordHash = password;
            Email = email;
        }
    }
}
