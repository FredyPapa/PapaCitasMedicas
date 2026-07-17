using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Domain.Common;
using System;

namespace Papa.CitasMedicas.Application.Features.Medicos.Create
{
    public class CreateMedicoCommand : ICommand<Result<Guid>>
    {
        public string ApellidoPaterno { get; set; } = default!;
        public string ApellidoMaterno { get; set; } = default!;
        public string Nombres { get; set; } = default!;
        public string DocumentoTipo { get; set; } = default!;
        public string DocumentoNumero { get; set; } = default!;
        public Guid EspecialidadId { get; set; }
    }
}
