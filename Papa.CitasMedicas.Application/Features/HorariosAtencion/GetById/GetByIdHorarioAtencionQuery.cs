using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Features.HorariosAtencion.GetById.DTO;
using Papa.CitasMedicas.Domain.Common;
using System;

namespace Papa.CitasMedicas.Application.Features.HorariosAtencion.GetById
{
    public class GetByIdHorarioAtencionQuery : IQuery<Result<GetHorarioAtencionResponse>>
    {
        public Guid Id { get; set; }
    }
}
