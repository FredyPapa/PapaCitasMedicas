using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Domain.Common;
using System;

namespace Papa.CitasMedicas.Application.Features.HorariosAtencion.Delete
{
    public class DeleteHorarioAtencionCommand : ICommand<Result>
    {
        public Guid Id { get; set; }
    }
}
