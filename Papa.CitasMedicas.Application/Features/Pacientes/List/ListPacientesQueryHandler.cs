using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.DTO;
using Papa.CitasMedicas.Application.Common.Utils;
using Papa.CitasMedicas.Application.Features.Pacientes.List.DTO;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;
using static Papa.CitasMedicas.Application.Features.Pacientes.List.ListPacientesQuery;

namespace Papa.CitasMedicas.Application.Features.Pacientes.List
{
    public class ListPacientesQueryHandler : IQueryHandler<ListPacientesQuery, Result<PagedResponse<ListPacientesResponse>>>
    {
        private readonly IPacienteRepository _repository;

        public ListPacientesQueryHandler(IPacienteRepository repository)
        {
            _repository = repository;
        }
        public async Task<Result<PagedResponse<ListPacientesResponse>>> HandleAsync(ListPacientesQuery query, CancellationToken cancellationToken = default)
        {
            var response = new PagedResponse<ListPacientesResponse>();

            var result = await _repository.ListAsync
                (
                    predicate: p => p.Estado,
                    selector: p => new ListPacientesResponse
                    {
                        Id = p.Id,
                        ApellidoPaterno = p.ApellidoPaterno,
                        ApellidoMaterno = p.ApellidoMaterno,
                        Nombres = p.Nombres,
                        Correo = p.Correo,
                        DocumentoTipo = p.DocumentoIdentidad.Tipo,
                        DocumentoNumero = p.DocumentoIdentidad.Numero,
                        CelularCodigoPais = p.NumeroCelular.CodigoPais,
                        CelularNumero = p.NumeroCelular.Numero
                    },
                    orderBy: p => p.ApellidoPaterno,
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
