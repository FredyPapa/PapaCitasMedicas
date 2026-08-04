using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Domain.Entities;
using Papa.CitasMedicas.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace Papa.CitasMedicas.Application.Features.Pacientes.Create
{
    public class CreatePacienteCommandHandler : ICommandHandler<CreatePacienteCommand, Result<Guid>>
    {
        private readonly IPacienteRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreatePacienteCommandHandler(IPacienteRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<Guid>> HandlerAsync(CreatePacienteCommand command, CancellationToken cancellationToken = default)
        {
            var pacienteExiste = await _repository.FindByPredicateAsync(p =>
                p.DocumentoIdentidad.Tipo == command.DocumentoTipo && p.DocumentoIdentidad.Numero == command.DocumentoNumero
            );

            if (pacienteExiste != null)
                return Result.Failure<Guid>("Ya existe un paciente con el mismo documento de identidad");

            //Documento
            var documento = DocumentoIdentidad.Crear(command.DocumentoTipo, command.DocumentoNumero);
            if (!documento.IsSuccess) return Result.Failure<Guid>(documento.Message!);

            //Celular
            var celular = NumeroCelular.Crear(command.CelularCodigoPais, command.CelularNumero);
            if (!celular.IsSuccess) return Result.Failure<Guid>(celular.Message!);

            //
            var paciente = Paciente.Crear(documento.Value!, command.ApellidoPaterno, command.ApellidoMaterno, command.Nombres, command.Correo, celular.Value!, command.UserName, command.Password);
            if (!paciente.IsSuccess) return Result.Failure<Guid>(paciente.Message!);

            await _repository.AddAsync(paciente.Value!);

            //Unit Of Work
            var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (saveResult.IsFailure)
                return Result.Failure<Guid>(saveResult.Errors!);

            return Result.Success(paciente.Value!.Id);
        }
    }
}
