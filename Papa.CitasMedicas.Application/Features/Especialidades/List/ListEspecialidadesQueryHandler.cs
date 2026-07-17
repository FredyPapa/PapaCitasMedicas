using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.DTO;
using Papa.CitasMedicas.Application.Common.Utils;
using Papa.CitasMedicas.Application.Features.Especialidades.List.DTO;
using Papa.CitasMedicas.Domain.Common;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Especialidades.List
{
    public class ListEspecialidadesQueryHandler : IQueryHandler<ListEspecialidadesQuery, Result<PagedResponse<ListEspecialidadesResponse>>>
    {
        private readonly IEspecialidadRepository _repository;

        public ListEspecialidadesQueryHandler(IEspecialidadRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<PagedResponse<ListEspecialidadesResponse>>> HandleAsync(ListEspecialidadesQuery query, CancellationToken cancellationToken = default)
        {
            var response = new PagedResponse<ListEspecialidadesResponse>();

            var result = await _repository.ListAsync(
                predicate: e => e.Estado,
                selector: e => new ListEspecialidadesResponse
                {
                    Id = e.Id,
                    Descripcion = e.Descripcion
                },
                orderBy: e => e.Descripcion,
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
