using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Features.Especialidades.GetById.DTO;
using Papa.CitasMedicas.Domain.Common;
using System;

namespace Papa.CitasMedicas.Application.Features.Especialidades.GetById
{
    public class GetByIdEspecialidadQuery : IQuery<Result<GetEspecialidadResponse>>
    {
        public Guid Id { get; set; }
    }
}
