using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Domain.Entities;
using Papa.CitasMedicas.Domain.ValueObjects;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Pagos.Create
{
    public class CreatePagoCommandHandler : ICommandHandler<CreatePagoCommand, Result<Guid>>
    {
        private readonly IPagoRepository _repository;
        private readonly ICitaRepository _citaRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreatePagoCommandHandler(IPagoRepository repository, ICitaRepository citaRepository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _citaRepository = citaRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> HandlerAsync(CreatePagoCommand command, CancellationToken cancellationToken = default)
        {
            // Validar si la cita existe
            var cita = await _citaRepository.GetByIdAsync(command.CitaId);
            if (cita == null)
                return Result.Failure<Guid>("La cita no existe.");

            var montoResult = Importe.Crear(command.MontoMoneda, command.MontoValor);
            if (!montoResult.IsSuccess)
                return Result.Failure<Guid>(montoResult.Message!);

            var pagoResult = Pago.Crear(command.CitaId, montoResult.Value!, command.FechaPago, command.Confirmado);
            if (!pagoResult.IsSuccess)
                return Result.Failure<Guid>(pagoResult.Message!);

            await _repository.AddAsync(pagoResult.Value!);

            //Unit Of Work
            var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (saveResult.IsFailure)
                return Result.Failure<Guid>(saveResult.Errors!);

            return Result.Success(pagoResult.Value!.Id);
        }
    }
}
