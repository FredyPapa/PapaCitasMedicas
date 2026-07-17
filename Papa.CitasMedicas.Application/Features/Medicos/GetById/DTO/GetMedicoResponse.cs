using System;

namespace Papa.CitasMedicas.Application.Features.Medicos.GetById.DTO
{
    public class GetMedicoResponse
    {
        public Guid Id { get; set; }
        public string ApellidoPaterno { get; set; } = string.Empty;
        public string ApellidoMaterno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string DocumentoTipo { get; set; } = string.Empty;
        public string DocumentoNumero { get; set; } = string.Empty;
        public Guid EspecialidadId { get; set; }
    }
}
