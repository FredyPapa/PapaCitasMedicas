using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Domain.Common;
using System;

namespace Papa.CitasMedicas.Application.Features.Especialidades.Delete
{
    public class DeleteEspecialidadCommand : ICommand<Result>
    {
        public Guid Id { get; set; }
    }
}
