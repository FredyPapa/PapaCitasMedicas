using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Features.Pacientes.Delete
{
    public class DeletePacienteCommandHandler : ICommandHandler<DeletePacienteCommand, Result>
    {
        private readonly IPacienteRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeletePacienteCommandHandler(IPacienteRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> HandlerAsync(DeletePacienteCommand command, CancellationToken cancellationToken = default)
        {
            //1. Verificar la existencia
            var paciente = await _repository.GetByIdAsync(command.Id);
            if (paciente is null) return Result.Failure("Paciente no encontrado");

            //2. Cambiar el estado
            paciente.Eliminar();

            //3. Guardar los cambios en la base de datos
            //Unit Of Work
            var saveResult = await _unitOfWork.SaveChangesAsync();

            if (saveResult.IsFailure)
                return Result.Failure(saveResult.Message!);

            return Result.Success("Se eliminó el paciente.");

        }
    }
}
