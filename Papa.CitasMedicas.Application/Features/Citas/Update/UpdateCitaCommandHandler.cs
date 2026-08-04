using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Domain.Entities;
using Papa.CitasMedicas.Domain.Enums;
using Papa.CitasMedicas.Domain.ValueObjects;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Citas.Update
{
    public class UpdateCitaCommandHandler : ICommandHandler<UpdateCitaCommand, Result>
    {
        private readonly ICitaRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCitaCommandHandler(ICitaRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> HandlerAsync(UpdateCitaCommand command, CancellationToken cancellationToken = default)
        {
            var cita = await _repository.GetByIdAsync(command.Id);
            if (cita is null) return Result.Failure("Cita no encontrada.");

            // Validar que el nuevo rango no se solape con otra cita activa del mismo médico
            var citaSolapada = await _repository.FindByPredicateAsync(c =>
                c.Id != command.Id &&
                c.MedicoId == command.MedicoId &&
                c.Estado &&
                c.EstadoCita != EstadoCita.Cancelada &&
                ((command.FechaInicio >= c.Horario.Inicio && command.FechaInicio < c.Horario.Fin) ||
                 (command.FechaFin > c.Horario.Inicio && command.FechaFin <= c.Horario.Fin) ||
                 (c.Horario.Inicio >= command.FechaInicio && c.Horario.Inicio < command.FechaFin))
            );

            if (citaSolapada != null)
                return Result.Failure("Ya existe otra cita reservada que se solapa con el rango de tiempo seleccionado para este médico.");

            var rangoResult = RangoTiempo.Crear(command.FechaInicio, command.FechaFin);
            if (!rangoResult.IsSuccess)
                return Result.Failure(rangoResult.Message!);

            var updateResult = Cita.Actualizar(cita, command.PacienteId, command.MedicoId, rangoResult.Value!, command.Costo);
            if (!updateResult.IsSuccess)
                return Result.Failure(updateResult.Message!);

            //Unit Of Work
            var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (saveResult.IsFailure)
                return Result.Failure(saveResult.Message!);

            return Result.Success("La cita fue actualizada");

        }
    }
}
