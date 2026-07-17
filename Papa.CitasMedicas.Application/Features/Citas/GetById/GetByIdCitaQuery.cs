using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Features.Citas.GetById.DTO;
using Papa.CitasMedicas.Domain.Common;
using System;

namespace Papa.CitasMedicas.Application.Features.Citas.GetById
{
    public class GetByIdCitaQuery : IQuery<Result<GetCitaResponse>>
    {
        public Guid Id { get; set; }
    }
}
