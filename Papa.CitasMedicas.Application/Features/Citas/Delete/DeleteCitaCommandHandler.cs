using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Citas.Delete
{
    public class DeleteCitaCommandHandler : ICommandHandler<DeleteCitaCommand, Result>
    {
        private readonly ICitaRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCitaCommandHandler(ICitaRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> HandlerAsync(DeleteCitaCommand command, CancellationToken cancellationToken = default)
        {
            var cita = await _repository.GetByIdAsync(command.Id);
            if (cita is null) return Result.Failure("Cita no encontrada.");

            cita.Eliminar();

            //Unit Of Work
            var saveResult = await _unitOfWork.SaveChangesAsync();

            if (saveResult.IsFailure)
                return Result.Failure(saveResult.Message!);

            return Result.Success("Se eliminó la cita.");

        }
    }
}
