using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Domain.Entities;
using Papa.CitasMedicas.Domain.ValueObjects;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.HorariosAtencion.Update
{
    public class UpdateHorarioAtencionCommandHandler : ICommandHandler<UpdateHorarioAtencionCommand, Result>
    {
        private readonly IHorarioAtencionRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateHorarioAtencionCommandHandler(IHorarioAtencionRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> HandlerAsync(UpdateHorarioAtencionCommand command, CancellationToken cancellationToken = default)
        {
            var horario = await _repository.GetByIdAsync(command.Id);
            if (horario is null) return Result.Failure("Horario de atención no encontrado.");

            // Validar que el nuevo rango no se solape con otro horario activo del mismo médico
            var horarioSolapado = await _repository.FindByPredicateAsync(h =>
                h.Id != command.Id &&
                h.MedicoId == command.MedicoId &&
                h.Estado &&
                ((command.FechaInicio >= h.Rango.Inicio && command.FechaInicio < h.Rango.Fin) ||
                 (command.FechaFin > h.Rango.Inicio && command.FechaFin <= h.Rango.Fin) ||
                 (h.Rango.Inicio >= command.FechaInicio && h.Rango.Inicio < command.FechaFin))
            );

            if (horarioSolapado != null)
                return Result.Failure("Ya existe otro horario que se cruza o se solapa con el rango de tiempo especificado para este médico.");

            var rangoResult = RangoTiempo.Crear(command.FechaInicio, command.FechaFin);
            if (!rangoResult.IsSuccess)
                return Result.Failure(rangoResult.Message!);

            var updateResult = HorarioAtencion.Actualizar(horario, command.MedicoId, rangoResult.Value!, command.EstaDisponible);
            if (!updateResult.IsSuccess)
                return Result.Failure(updateResult.Message!);

            //Unit Of Work
            var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (saveResult.IsFailure)
                return Result.Failure(saveResult.Message!);

            return Result.Success("El horario de atención fue actualizado");

        }
    }
}
