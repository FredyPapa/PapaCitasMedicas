using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Features.Especialidades.GetById.DTO;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Especialidades.GetById
{
    public class GetByIdEspecialidadQueryHandler : IQueryHandler<GetByIdEspecialidadQuery, Result<GetEspecialidadResponse>>
    {
        private readonly IEspecialidadRepository _repository;

        public GetByIdEspecialidadQueryHandler(IEspecialidadRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<GetEspecialidadResponse>> HandleAsync(GetByIdEspecialidadQuery query, CancellationToken cancellationToken = default)
        {
            var result = await _repository.GetByIdAsync(query.Id);

            if (result == null)
            {
                return Result.Failure<GetEspecialidadResponse>($"Especialidad con Id {query.Id} no encontrada.");
            }

            var response = new GetEspecialidadResponse
            {
                Id = result.Id,
                Descripcion = result.Descripcion
            };

            return Result.Success(response);
        }
    }
}
