using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Features.Pagos.GetById.DTO;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Pagos.GetById
{
    public class GetByIdPagoQueryHandler : IQueryHandler<GetByIdPagoQuery, Result<GetPagoResponse>>
    {
        private readonly IPagoRepository _repository;

        public GetByIdPagoQueryHandler(IPagoRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<GetPagoResponse>> HandleAsync(GetByIdPagoQuery query, CancellationToken cancellationToken = default)
        {
            var result = await _repository.GetByIdAsync(query.Id);

            if (result == null)
            {
                return Result.Failure<GetPagoResponse>($"Pago con Id {query.Id} no encontrado.");
            }

            var response = new GetPagoResponse
            {
                Id = result.Id,
                CitaId = result.CitaId,
                MontoValor = result.Monto.Monto,
                MontoMoneda = result.Monto.Moneda,
                FechaPago = result.FechaPago,
                Confirmado = result.Confirmado
            };

            return Result.Success(response);
        }
    }
}
