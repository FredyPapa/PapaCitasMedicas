using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Features.Medicos.GetById.DTO;
using Papa.CitasMedicas.Domain.Common;
using System;

namespace Papa.CitasMedicas.Application.Features.Medicos.GetById
{
    public class GetByIdMedicoQuery : IQuery<Result<GetMedicoResponse>>
    {
        public Guid Id { get; set; }
    }
}
