using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Domain.Common;
using System;

namespace Papa.CitasMedicas.Application.Features.Medicos.Delete
{
    public class DeleteMedicoCommand : ICommand<Result>
    {
        public Guid Id { get; set; }
    }
}
