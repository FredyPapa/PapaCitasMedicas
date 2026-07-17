using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Domain.Common;
using System;

namespace Papa.CitasMedicas.Application.Features.HorariosAtencion.Create
{
    public class CreateHorarioAtencionCommand : ICommand<Result<Guid>>
    {
        public Guid MedicoId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public bool EstaDisponible { get; set; } = true;
    }
}
