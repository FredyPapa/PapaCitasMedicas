using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Domain.Entities;
using Papa.CitasMedicas.Domain.ValueObjects;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Pagos.Update
{
    public class UpdatePagoCommandHandler : ICommandHandler<UpdatePagoCommand, Result>
    {
        private readonly IPagoRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdatePagoCommandHandler(IPagoRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> HandlerAsync(UpdatePagoCommand command, CancellationToken cancellationToken = default)
        {
            var pago = await _repository.GetByIdAsync(command.Id);
            if (pago is null) return Result.Failure("Pago no encontrado.");

            var montoResult = Importe.Crear(command.MontoMoneda, command.MontoValor);
            if (!montoResult.IsSuccess)
                return Result.Failure(montoResult.Message!);

            var updateResult = Pago.Actualizar(pago, command.CitaId, montoResult.Value!, command.FechaPago, command.Confirmado);
            if (!updateResult.IsSuccess)
                return Result.Failure(updateResult.Message!);

            //Unit Of Work
            var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (saveResult.IsFailure)
                return Result.Failure(saveResult.Message!);

            return Result.Success("El pago fue actualizado");

        }
    }
}
