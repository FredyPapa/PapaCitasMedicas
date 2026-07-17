using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Features.HorariosAtencion.GetById.DTO;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.HorariosAtencion.GetById
{
    public class GetByIdHorarioAtencionQueryHandler : IQueryHandler<GetByIdHorarioAtencionQuery, Result<GetHorarioAtencionResponse>>
    {
        private readonly IHorarioAtencionRepository _repository;

        public GetByIdHorarioAtencionQueryHandler(IHorarioAtencionRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<GetHorarioAtencionResponse>> HandleAsync(GetByIdHorarioAtencionQuery query, CancellationToken cancellationToken = default)
        {
            var result = await _repository.GetByIdAsync(query.Id);

            if (result == null)
            {
                return Result.Failure<GetHorarioAtencionResponse>($"Horario de atención con Id {query.Id} no encontrado.");
            }

            var response = new GetHorarioAtencionResponse
            {
                Id = result.Id,
                MedicoId = result.MedicoId,
                FechaInicio = result.Rango.Inicio,
                FechaFin = result.Rango.Fin,
                EstaDisponible = result.EstaDisponible
            };

            return Result.Success(response);
        }
    }
}
