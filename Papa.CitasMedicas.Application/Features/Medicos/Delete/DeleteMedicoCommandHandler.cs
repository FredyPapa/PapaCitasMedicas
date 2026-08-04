using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Medicos.Delete
{
    public class DeleteMedicoCommandHandler : ICommandHandler<DeleteMedicoCommand, Result>
    {
        private readonly IMedicoRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteMedicoCommandHandler(IMedicoRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> HandlerAsync(DeleteMedicoCommand command, CancellationToken cancellationToken = default)
        {
            var medico = await _repository.GetByIdAsync(command.Id);
            if (medico is null) return Result.Failure("Médico no encontrado.");

            medico.Eliminar();

            //Unit Of Work
            var saveResult = await _unitOfWork.SaveChangesAsync();

            if (saveResult.IsFailure)
                return Result.Failure(saveResult.Message!);

            return Result.Success("Se eliminó el médico.");
        }
    }
}
