using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Features.Pacientes.List.DTO
{
    public class ListPacientesResponse
    {
        public Guid Id { get; set; }
        public string ApellidoPaterno { get; set; } = string.Empty;
        public string ApellidoMaterno { get; set; } = string.Empty;
        public string Nombres { get; set; } = string.Empty;
        public string? Correo { get; set; } = string.Empty;
        public string DocumentoTipo { get; set; } = string.Empty;
        public string DocumentoNumero { get; set; } = string.Empty;
        public string CelularCodigoPais { get; set; } = string.Empty;
        public string CelularNumero { get; set; } = string.Empty;
    }
}
