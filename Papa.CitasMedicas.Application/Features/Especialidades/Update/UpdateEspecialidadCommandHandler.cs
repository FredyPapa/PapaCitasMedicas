using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Especialidades.Update
{
    public class UpdateEspecialidadCommandHandler : ICommandHandler<UpdateEspecialidadCommand, Result>
    {
        private readonly IEspecialidadRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateEspecialidadCommandHandler(IEspecialidadRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> HandlerAsync(UpdateEspecialidadCommand command, CancellationToken cancellationToken = default)
        {
            var especialidad = await _repository.GetByIdAsync(command.Id);
            if (especialidad is null) return Result.Failure("Especialidad no encontrada.");

            // Validar que la nueva descripción no esté siendo usada por otra especialidad
            var especialidadDuplicada = await _repository.FindByPredicateAsync(e =>
                e.Id != command.Id && e.Descripcion.ToLower() == command.Descripcion.ToLower()
            );
            if (especialidadDuplicada != null)
                return Result.Failure("Ya existe otra especialidad con la misma descripción.");

            var updateResult = Especialidad.Actualizar(especialidad, command.Descripcion);
            if (!updateResult.IsSuccess)
                return Result.Failure(updateResult.Message!);

            //Unit Of Work
            var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (saveResult.IsFailure)
                return Result.Failure(saveResult.Message!);

            return Result.Success("La especialidad fue actualizada");

        }
    }
}
