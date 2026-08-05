using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Domain.Entities;
using Papa.CitasMedicas.Domain.Enums;
using Papa.CitasMedicas.Domain.ValueObjects;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Citas.Create
{
    public class CreateCitaCommandHandler : ICommandHandler<CreateCitaCommand, Result<Guid>>
    {
        private readonly ICitaRepository _repository;
        private readonly IPacienteRepository _pacienteRepository;
        private readonly IMedicoRepository _medicoRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateCitaCommandHandler(
            ICitaRepository repository, 
            IPacienteRepository pacienteRepository,
            IMedicoRepository medicoRepository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _pacienteRepository = pacienteRepository;
            _medicoRepository = medicoRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Guid>> HandlerAsync(CreateCitaCommand command, CancellationToken cancellationToken = default)
        {
            // Validar si el paciente existe
            var paciente = await _pacienteRepository.GetByIdAsync(command.PacienteId);
            if (paciente == null)
                return Result.Failure<Guid>("El paciente no existe.");

            // Validar si el médico existe
            var medico = await _medicoRepository.GetByIdAsync(command.MedicoId);
            if (medico == null)
                return Result.Failure<Guid>("El médico no existe.");

            // Validar si el médico ya tiene otra cita activa a la misma hora o si se cruzan los horarios
            var citaSolapada = await _repository.FindByPredicateAsync(c =>
                c.MedicoId == command.MedicoId &&
                c.Estado &&
                c.EstadoCita != EstadoCita.Cancelada &&
                ((command.FechaInicio >= c.Horario.Inicio && command.FechaInicio < c.Horario.Fin) ||
                 (command.FechaFin > c.Horario.Inicio && command.FechaFin <= c.Horario.Fin) ||
                 (c.Horario.Inicio >= command.FechaInicio && c.Horario.Inicio < command.FechaFin))
            );

            if (citaSolapada != null)
                return Result.Failure<Guid>("El médico ya tiene una cita reservada que se solapa con el rango de tiempo seleccionado.");

            var rangoResult = RangoTiempo.Crear(command.FechaInicio, command.FechaFin);
            if (!rangoResult.IsSuccess)
                return Result.Failure<Guid>(rangoResult.Message!);

            var citaResult = Cita.Crear(command.PacienteId, command.MedicoId, rangoResult.Value!, command.Costo);
            if (!citaResult.IsSuccess)
                return Result.Failure<Guid>(citaResult.Message!);

            await _repository.AddAsync(citaResult.Value!);

            //Unit Of Work
            var saveResult = await _unitOfWork.SaveChangesAsync(cancellationToken);

            if (saveResult.IsFailure)
                return Result.Failure<Guid>(saveResult.Errors!);

            return Result.Success(citaResult.Value!.Id);
        }
    }
}
