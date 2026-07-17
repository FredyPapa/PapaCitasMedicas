using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Domain.Common;
using System;

namespace Papa.CitasMedicas.Application.Features.HorariosAtencion.Update
{
    public class UpdateHorarioAtencionCommand : ICommand<Result>
    {
        public Guid Id { get; set; }
        public Guid MedicoId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public bool EstaDisponible { get; set; }
    }
}
