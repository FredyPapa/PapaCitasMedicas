using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.DTO;
using Papa.CitasMedicas.Application.Common.Utils;
using Papa.CitasMedicas.Application.Features.HorariosAtencion.List.DTO;
using Papa.CitasMedicas.Domain.Common;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.HorariosAtencion.List
{
    public class ListHorariosAtencionQueryHandler : IQueryHandler<ListHorariosAtencionQuery, Result<PagedResponse<ListHorariosAtencionResponse>>>
    {
        private readonly IHorarioAtencionRepository _repository;

        public ListHorariosAtencionQueryHandler(IHorarioAtencionRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<PagedResponse<ListHorariosAtencionResponse>>> HandleAsync(ListHorariosAtencionQuery query, CancellationToken cancellationToken = default)
        {
            var response = new PagedResponse<ListHorariosAtencionResponse>();

            var result = await _repository.ListAsync(
                predicate: h => h.Estado,
                selector: h => new ListHorariosAtencionResponse
                {
                    Id = h.Id,
                    Medico = h.Medico.Nombres + " " + h.Medico.ApellidoPaterno + " " + h.Medico.ApellidoMaterno,
                    FechaInicio = h.Rango.Inicio,
                    FechaFin = h.Rango.Fin,
                    EstaDisponible = h.EstaDisponible
                },
                orderBy: h => h.Rango.Inicio,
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
