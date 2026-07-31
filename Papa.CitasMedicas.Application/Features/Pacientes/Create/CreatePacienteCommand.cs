using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Features.Pacientes.Create
{
    public class CreatePacienteCommand : ICommand<Result<Guid>>
    {
        public string ApellidoPaterno { get; set; } = default!;
        public string ApellidoMaterno { get; set; } = default!;
        public string Nombres { get; set; } = default!;
        public string? Correo { get; set; } = default!;
        public string DocumentoTipo { get; set; } = default!;
        public string DocumentoNumero { get; set; } = default!;
        public string CelularCodigoPais { get; set; } = default!;
        public string CelularNumero { get; set; } = default!;
        public string UserName { get; set; } = default!;
        public string Password { get; set; } = default!;

    }
}
