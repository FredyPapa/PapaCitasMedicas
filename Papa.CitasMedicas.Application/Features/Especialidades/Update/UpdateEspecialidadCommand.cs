using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Domain.Common;
using System;

namespace Papa.CitasMedicas.Application.Features.Especialidades.Update
{
    public class UpdateEspecialidadCommand : ICommand<Result>
    {
        public Guid Id { get; set; }
        public string Descripcion { get; set; } = default!;
    }
}
