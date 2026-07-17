using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Features.Pagos.GetById.DTO;
using Papa.CitasMedicas.Domain.Common;
using System;

namespace Papa.CitasMedicas.Application.Features.Pagos.GetById
{
    public class GetByIdPagoQuery : IQuery<Result<GetPagoResponse>>
    {
        public Guid Id { get; set; }
    }
}
