using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Especialidades.Delete
{
    public class DeleteEspecialidadCommandHandler : ICommandHandler<DeleteEspecialidadCommand, Result>
    {
        private readonly IEspecialidadRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteEspecialidadCommandHandler(IEspecialidadRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> HandlerAsync(DeleteEspecialidadCommand command, CancellationToken cancellationToken = default)
        {
            var especialidad = await _repository.GetByIdAsync(command.Id);
            if (especialidad is null) return Result.Failure("Especialidad no encontrada.");

            especialidad.Eliminar();

            //Unit Of Work
            var saveResult = await _unitOfWork.SaveChangesAsync();

            if (saveResult.IsFailure)
                return Result.Failure(saveResult.Message!);

            return Result.Success("Se eliminó la especialidad.");

        }
    }
}
