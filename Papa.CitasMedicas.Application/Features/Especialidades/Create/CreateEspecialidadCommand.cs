using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Domain.Common;
using System;

namespace Papa.CitasMedicas.Application.Features.Especialidades.Create
{
    public class CreateEspecialidadCommand : ICommand<Result<Guid>>
    {
        public string Descripcion { get; set; } = default!;
    }
}
