using Papa.CitasMedicas.Application.Common.Contract.Services.Auth;
using Papa.CitasMedicas.Application.Common.Model.Auth;
using Papa.CitasMedicas.Domain.Events;
using Papa.CitasMedicas.Domain.Events.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Features.Users.Create
{
    public class CreateUserEventHandler : IDomainEventHandler<CreatePacienteDomainEvent>
    {
        private readonly IUserService _service;

        public CreateUserEventHandler(IUserService service)
        {
            _service = service;
        }

        public async Task HandlerAsync(CreatePacienteDomainEvent domainEvent)
        {
            var user = User.Crear(domainEvent.UserName, domainEvent.PasswordHash, domainEvent.FullName, domainEvent.Email, domainEvent.PacienteId, domainEvent.Id.ToString(), domainEvent.Role);

            if (!user.IsSuccess) throw new ApplicationException(string.Join(',', user.Errors));

            var result = await _service.CreateAsync(user.Value!);
        }
    }
}
