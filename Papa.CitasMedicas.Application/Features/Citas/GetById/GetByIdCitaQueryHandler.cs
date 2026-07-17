using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Features.Citas.GetById.DTO;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Citas.GetById
{
    public class GetByIdCitaQueryHandler : IQueryHandler<GetByIdCitaQuery, Result<GetCitaResponse>>
    {
        private readonly ICitaRepository _repository;

        public GetByIdCitaQueryHandler(ICitaRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<GetCitaResponse>> HandleAsync(GetByIdCitaQuery query, CancellationToken cancellationToken = default)
        {
            var result = await _repository.GetByIdAsync(query.Id);

            if (result == null)
            {
                return Result.Failure<GetCitaResponse>($"Cita con Id {query.Id} no encontrada.");
            }

            var response = new GetCitaResponse
            {
                Id = result.Id,
                PacienteId = result.PacienteId,
                MedicoId = result.MedicoId,
                FechaInicio = result.Horario.Inicio,
                FechaFin = result.Horario.Fin,
                EstadoCita = result.EstadoCita,
                Costo = result.Costo
            };

            return Result.Success(response);
        }
    }
}
