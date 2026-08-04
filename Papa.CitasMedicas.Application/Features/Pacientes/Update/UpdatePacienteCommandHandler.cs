using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Domain.Entities;
using Papa.CitasMedicas.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Features.Pacientes.Update
{
    public class UpdatePacienteCommandHandler : ICommandHandler<UpdatePacienteCommand, Result>
    {
        private readonly IPacienteRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdatePacienteCommandHandler(IPacienteRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> HandlerAsync(UpdatePacienteCommand command, CancellationToken cancellationToken)
        {
            //1. Verificar la existencia
            var paciente = await _repository.GetByIdAsync(command.Id);
            if (paciente is null) return Result.Failure("Paciente no encontrado");

            // Validar que el nuevo documento no esté siendo usado por OTRO paciente
            var documentoDuplicado = await _repository.FindByPredicateAsync(p =>
                p.Id != command.Id &&
                p.DocumentoIdentidad.Tipo == command.DocumentoTipo &&
                p.DocumentoIdentidad.Numero == command.DocumentoNumero
            );
            if (documentoDuplicado != null)
                return Result.Failure("Ya existe otro paciente con el mismo documento de identidad.");

            //2. crear las instancias con los nuevos valores
            var documento = DocumentoIdentidad.Crear(command.DocumentoTipo, command.DocumentoNumero);
            if (!documento.IsSuccess) return Result.Failure(documento.Message!);

            var celular = NumeroCelular.Crear(command.CelularCodigoPais, command.CelularNumero);
            if (!celular.IsSuccess) return Result.Failure(celular.Message!);

            var pacienteActualizado = Paciente.Actualizar(
                paciente,
                documento.Value!,
                command.ApellidoPaterno,
                command.ApellidoMaterno,
                command.Nombres,
                command.Correo,
                celular.Value!);

            if (!pacienteActualizado.IsSuccess) return Result.Failure(pacienteActualizado.Message!);

            //3. Guardar los cambios en la base de datos - Unitofwork
            //Unit Of Work
            var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (saveResult.IsFailure)
                return Result.Failure(saveResult.Message!);

            return Result.Success("El paciente fue actualizado");

        }
    }
}
