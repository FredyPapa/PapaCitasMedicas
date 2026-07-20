using Papa.CitasMedicas.Domain.Enums;
using System;

namespace Papa.CitasMedicas.Application.Features.Citas.List.DTO
{
    public class ListCitasResponse
    {
        public Guid Id { get; set; }
        public string Paciente { get; set; } = string.Empty;
        public string Medico { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public EstadoCita EstadoCita { get; set; }
        public decimal Costo { get; set; }
    }
}
