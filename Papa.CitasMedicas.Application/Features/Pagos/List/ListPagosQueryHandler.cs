using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.DTO;
using Papa.CitasMedicas.Application.Common.Utils;
using Papa.CitasMedicas.Application.Features.Pagos.List.DTO;
using Papa.CitasMedicas.Domain.Common;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Pagos.List
{
    public class ListPagosQueryHandler : IQueryHandler<ListPagosQuery, Result<PagedResponse<ListPagosResponse>>>
    {
        private readonly IPagoRepository _repository;

        public ListPagosQueryHandler(IPagoRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<PagedResponse<ListPagosResponse>>> HandleAsync(ListPagosQuery query, CancellationToken cancellationToken = default)
        {
            var response = new PagedResponse<ListPagosResponse>();

            var result = await _repository.ListAsync(
                predicate: p => p.Estado,
                selector: p => new ListPagosResponse
                {
                    Id = p.Id,
                    CitaId = p.CitaId,
                    MontoValor = p.Monto.Monto,
                    MontoMoneda = p.Monto.Moneda,
                    FechaPago = p.FechaPago,
                    Confirmado = p.Confirmado
                },
                orderBy: p => p.FechaPago,
                page: query.PageNumber,
                pageSize: query.PageSize
            );

            response.Data = result.Result;
            response.TotalRows = result.TotalCount;
            response.TotalRowsPerPage = response.Data.Count;
            response.TotalPages = Helpers.CalculateTotalPages(result.TotalCount, query.PageSize).Value;

            return Result.Success(response);
        }
    }
}
