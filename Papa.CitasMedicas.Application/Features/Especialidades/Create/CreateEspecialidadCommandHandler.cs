using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Especialidades.Create
{
    public class CreateEspecialidadCommandHandler : ICommandHandler<CreateEspecialidadCommand, Result<Guid>>
    {
        private readonly IEspecialidadRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateEspecialidadCommandHandler(IEspecialidadRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> HandlerAsync(CreateEspecialidadCommand command, CancellationToken cancellationToken = default)
        {
            var especialidadExiste = await _repository.FindByPredicateAsync(e =>
                e.Descripcion.ToLower() == command.Descripcion.ToLower()
            );

            if (especialidadExiste != null)
                return Result.Failure<Guid>("Ya existe una especialidad con la misma descripción.");

            var especialidadResult = Especialidad.Crear(command.Descripcion);
            if (!especialidadResult.IsSuccess)
                return Result.Failure<Guid>(especialidadResult.Message!);

            await _repository.AddAsync(especialidadResult.Value!);

            //Unit Of Work
            var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (saveResult.IsFailure)
                return Result.Failure<Guid>(saveResult.Errors!);

            return Result.Success(especialidadResult.Value!.Id);

        }
    }
}
