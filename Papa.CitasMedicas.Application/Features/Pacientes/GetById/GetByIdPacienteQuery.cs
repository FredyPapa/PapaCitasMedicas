using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Features.Pacientes.GetById.DTO;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Features.Pacientes.GetById
{
    public class GetByIdPacienteQuery : IQuery<Result<GetPacienteResponse>>
    {
        public Guid Id { get; set; }
    }
}
