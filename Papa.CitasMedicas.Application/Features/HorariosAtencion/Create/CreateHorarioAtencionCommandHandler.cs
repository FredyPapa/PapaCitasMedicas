using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Domain.Entities;
using Papa.CitasMedicas.Domain.ValueObjects;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.HorariosAtencion.Create
{
    public class CreateHorarioAtencionCommandHandler : ICommandHandler<CreateHorarioAtencionCommand, Result<Guid>>
    {
        private readonly IHorarioAtencionRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateHorarioAtencionCommandHandler(IHorarioAtencionRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> HandlerAsync(CreateHorarioAtencionCommand command, CancellationToken cancellationToken = default)
        {
            // Validar si el horario ya está registrado o se solapa para el mismo médico
            var horarioSolapado = await _repository.FindByPredicateAsync(h =>
                h.MedicoId == command.MedicoId &&
                h.Estado &&
                ((command.FechaInicio >= h.Rango.Inicio && command.FechaInicio < h.Rango.Fin) ||
                 (command.FechaFin > h.Rango.Inicio && command.FechaFin <= h.Rango.Fin) ||
                 (h.Rango.Inicio >= command.FechaInicio && h.Rango.Inicio < command.FechaFin))
            );

            if (horarioSolapado != null)
                return Result.Failure<Guid>("Ya existe un horario que se cruza o se solapa con el rango de tiempo especificado para este médico.");

            var rangoResult = RangoTiempo.Crear(command.FechaInicio, command.FechaFin);
            if (!rangoResult.IsSuccess)
                return Result.Failure<Guid>(rangoResult.Message!);

            var horarioResult = HorarioAtencion.Crear(command.MedicoId, rangoResult.Value!, command.EstaDisponible);
            if (!horarioResult.IsSuccess)
                return Result.Failure<Guid>(horarioResult.Message!);

            await _repository.AddAsync(horarioResult.Value!);

            //Unit Of Work
            var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (saveResult.IsFailure)
                return Result.Failure<Guid>(saveResult.Errors!);

            return Result.Success(horarioResult.Value!.Id);
        }
    }
}
