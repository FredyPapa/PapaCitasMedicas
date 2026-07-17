using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Domain.Common;
using System;

namespace Papa.CitasMedicas.Application.Features.Medicos.Update
{
    public class UpdateMedicoCommand : ICommand<Result>
    {
        public Guid Id { get; set; }
        public string ApellidoPaterno { get; set; } = default!;
        public string ApellidoMaterno { get; set; } = default!;
        public string Nombres { get; set; } = default!;
        public string DocumentoTipo { get; set; } = default!;
        public string DocumentoNumero { get; set; } = default!;
        public Guid EspecialidadId { get; set; }
    }
}
