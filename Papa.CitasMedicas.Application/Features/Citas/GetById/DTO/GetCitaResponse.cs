using Papa.CitasMedicas.Domain.Enums;
using System;

namespace Papa.CitasMedicas.Application.Features.Citas.GetById.DTO
{
    public class GetCitaResponse
    {
        public Guid Id { get; set; }
        public Guid PacienteId { get; set; }
        public Guid MedicoId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public EstadoCita EstadoCita { get; set; }
        public decimal Costo { get; set; }
    }
}
