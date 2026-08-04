using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Domain.Entities;
using Papa.CitasMedicas.Domain.ValueObjects;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Medicos.Update
{
    public class UpdateMedicoCommandHandler : ICommandHandler<UpdateMedicoCommand, Result>
    {
        private readonly IMedicoRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateMedicoCommandHandler(IMedicoRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> HandlerAsync(UpdateMedicoCommand command, CancellationToken cancellationToken = default)
        {
            var medico = await _repository.GetByIdAsync(command.Id);
            if (medico is null) return Result.Failure("Médico no encontrado.");

            // Validar que el nuevo documento no esté siendo usado por otro médico
            var medicoDuplicado = await _repository.FindByPredicateAsync(m =>
                m.Id != command.Id &&
                m.DocumentoIdentidad.Tipo == command.DocumentoTipo &&
                m.DocumentoIdentidad.Numero == command.DocumentoNumero
            );
            if (medicoDuplicado != null)
                return Result.Failure("Ya existe otro médico con el mismo documento de identidad.");

            var documentoResult = DocumentoIdentidad.Crear(command.DocumentoTipo, command.DocumentoNumero);
            if (!documentoResult.IsSuccess)
                return Result.Failure(documentoResult.Message!);

            var updateResult = Medico.Actualizar(medico, documentoResult.Value!, command.ApellidoPaterno, command.ApellidoMaterno, command.Nombres, command.EspecialidadId);
            if (!updateResult.IsSuccess)
                return Result.Failure(updateResult.Message!);

            //Unit Of Work
            var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (saveResult.IsFailure)
                return Result.Failure(saveResult.Message!);

            return Result.Success("El médico fue actualizado");

        }
    }
}
