using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.DTO;
using Papa.CitasMedicas.Application.Common.Utils;
using Papa.CitasMedicas.Application.Features.Medicos.List.DTO;
using Papa.CitasMedicas.Domain.Common;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Medicos.List
{
    public class ListMedicosQueryHandler : IQueryHandler<ListMedicosQuery, Result<PagedResponse<ListMedicosResponse>>>
    {
        private readonly IMedicoRepository _repository;

        public ListMedicosQueryHandler(IMedicoRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<PagedResponse<ListMedicosResponse>>> HandleAsync(ListMedicosQuery query, CancellationToken cancellationToken = default)
        {
            var response = new PagedResponse<ListMedicosResponse>();

            var result = await _repository.ListAsync(
                predicate: m => m.Estado,
                selector: m => new ListMedicosResponse
                {
                    Id = m.Id,
                    ApellidoPaterno = m.ApellidoPaterno,
                    ApellidoMaterno = m.ApellidoMaterno,
                    Nombres = m.Nombres,
                    DocumentoTipo = m.DocumentoIdentidad.Tipo,
                    DocumentoNumero = m.DocumentoIdentidad.Numero,
                    Especialidad = m.Especialidad.Descripcion
                },
                orderBy: m => m.ApellidoPaterno,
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
