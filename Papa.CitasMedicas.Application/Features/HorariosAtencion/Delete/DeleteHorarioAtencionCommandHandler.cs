using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.HorariosAtencion.Delete
{
    public class DeleteHorarioAtencionCommandHandler : ICommandHandler<DeleteHorarioAtencionCommand, Result>
    {
        private readonly IHorarioAtencionRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteHorarioAtencionCommandHandler(IHorarioAtencionRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> HandlerAsync(DeleteHorarioAtencionCommand command, CancellationToken cancellationToken = default)
        {
            var horario = await _repository.GetByIdAsync(command.Id);
            if (horario is null) return Result.Failure("Horario de atención no encontrado.");

            horario.Eliminar();

            //Unit Of Work
            var saveResult = await _unitOfWork.SaveChangesAsync();

            if (saveResult.IsFailure)
                return Result.Failure(saveResult.Message!);

            return Result.Success("Se eliminó el horario de atención.");

        }
    }
}
