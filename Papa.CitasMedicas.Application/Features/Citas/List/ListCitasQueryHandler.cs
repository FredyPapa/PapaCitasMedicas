using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.DTO;
using Papa.CitasMedicas.Application.Common.Utils;
using Papa.CitasMedicas.Application.Features.Citas.List.DTO;
using Papa.CitasMedicas.Domain.Common;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Citas.List
{
    public class ListCitasQueryHandler : IQueryHandler<ListCitasQuery, Result<PagedResponse<ListCitasResponse>>>
    {
        private readonly ICitaRepository _repository;

        public ListCitasQueryHandler(ICitaRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<PagedResponse<ListCitasResponse>>> HandleAsync(ListCitasQuery query, CancellationToken cancellationToken = default)
        {
            var response = new PagedResponse<ListCitasResponse>();

            var result = await _repository.ListAsync(
                predicate: c => c.Estado,
                selector: c => new ListCitasResponse
                {
                    Id = c.Id,
                    Paciente = c.Paciente.Nombres + " " + c.Paciente.ApellidoPaterno + " " + c.Paciente.ApellidoMaterno,
                    Medico = c.Medico.Nombres + " " + c.Medico.ApellidoPaterno + " " + c.Medico.ApellidoMaterno,
                    FechaInicio = c.Horario.Inicio,
                    FechaFin = c.Horario.Fin,
                    EstadoCita = c.EstadoCita,
                    Costo = c.Costo
                },
                orderBy: c => c.Horario.Inicio,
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
