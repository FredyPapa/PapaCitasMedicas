using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Features.Pacientes.GetById.DTO
{
    public class GetPacienteResponse
    {
        public string ApellidoPaterno { get; set; } = String.Empty!;
        public string ApellidoMaterno { get; set; } = String.Empty!;
        public string Nombres { get; set; } = String.Empty!;
        public string? Correo { get; set; } = String.Empty!;
        public string DocumentoTipo { get; set; } = String.Empty!;
        public string DocumentoNumero { get; set; } = String.Empty!;
        public string CelularCodigoPais { get; set; } = String.Empty!;
        public string CelularNumero { get; set; } = String.Empty!;
    }
}
