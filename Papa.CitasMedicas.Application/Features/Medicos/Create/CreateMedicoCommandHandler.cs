using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Domain.Entities;
using Papa.CitasMedicas.Domain.ValueObjects;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Medicos.Create
{
    public class CreateMedicoCommandHandler : ICommandHandler<CreateMedicoCommand, Result<Guid>>
    {
        private readonly IMedicoRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateMedicoCommandHandler(IMedicoRepository repository, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> HandlerAsync(CreateMedicoCommand command, CancellationToken cancellationToken = default)
        {
            var medicoExiste = await _repository.FindByPredicateAsync(m =>
                m.DocumentoIdentidad.Tipo == command.DocumentoTipo && m.DocumentoIdentidad.Numero == command.DocumentoNumero
            );

            if (medicoExiste != null)
                return Result.Failure<Guid>("Ya existe un médico con el mismo documento de identidad.");

            var documentoResult = DocumentoIdentidad.Crear(command.DocumentoTipo, command.DocumentoNumero);
            if (!documentoResult.IsSuccess)
                return Result.Failure<Guid>(documentoResult.Message!);

            var medicoResult = Medico.Crear(documentoResult.Value!, command.ApellidoPaterno, command.ApellidoMaterno, command.Nombres, command.EspecialidadId);
            if (!medicoResult.IsSuccess)
                return Result.Failure<Guid>(medicoResult.Message!);

            await _repository.AddAsync(medicoResult.Value!);

            //Unit Of Work
            var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (saveResult.IsFailure)
                return Result.Failure<Guid>(saveResult.Errors!);

            return Result.Success(medicoResult.Value!.Id);
        }
    }
}
