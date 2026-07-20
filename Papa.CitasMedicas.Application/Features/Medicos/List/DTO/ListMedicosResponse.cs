using System;

namespace Papa.CitasMedicas.Application.Features.Medicos.List.DTO
{
    public class ListMedicosResponse
    {
        public Guid Id { get; set; }
        public string ApellidoPaterno { get; set; } = string.Empty;
        public string ApellidoMaterno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string DocumentoTipo { get; set; } = string.Empty;
        public string DocumentoNumero { get; set; } = string.Empty;
        public string Especialidad { get; set; } = string.Empty;
    }
}
