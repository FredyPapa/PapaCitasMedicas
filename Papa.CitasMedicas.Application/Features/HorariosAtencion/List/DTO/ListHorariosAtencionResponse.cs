using System;

namespace Papa.CitasMedicas.Application.Features.HorariosAtencion.List.DTO
{
    public class ListHorariosAtencionResponse
    {
        public Guid Id { get; set; }
        public Guid MedicoId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public bool EstaDisponible { get; set; }
    }
}
