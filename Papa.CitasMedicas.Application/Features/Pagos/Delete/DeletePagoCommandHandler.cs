using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Pagos.Delete
{
    public class DeletePagoCommandHandler : ICommandHandler<DeletePagoCommand, Result>
    {
        private readonly IPagoRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeletePagoCommandHandler(IPagoRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> HandlerAsync(DeletePagoCommand command, CancellationToken cancellationToken = default)
        {
            var pago = await _repository.GetByIdAsync(command.Id);
            if (pago is null) return Result.Failure("Pago no encontrado.");

            pago.Eliminar();

            //Unit Of Work
            var saveResult = await _unitOfWork.SaveChangesAsync();

            if (saveResult.IsFailure)
                return Result.Failure(saveResult.Message!);

            return Result.Success("Se eliminó el pago.");

        }
    }
}
