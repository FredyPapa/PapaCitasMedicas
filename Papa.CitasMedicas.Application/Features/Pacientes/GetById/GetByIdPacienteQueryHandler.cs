using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Features.Pacientes.GetById.DTO;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Features.Pacientes.GetById
{
    public class GetByIdPacienteQueryHandler : IQueryHandler<GetByIdPacienteQuery, Result<GetPacienteResponse>>
    {
        private readonly IPacienteRepository _repository;

        public GetByIdPacienteQueryHandler(IPacienteRepository repository)
        {
            _repository = repository;
        }
        public async Task<Result<GetPacienteResponse>> HandleAsync(GetByIdPacienteQuery query, CancellationToken cancellationToken = default)
        {
            var result = await _repository.GetByIdAsync(query.Id);

            if (result == null)
            {
                return Result.Failure<GetPacienteResponse>($"Paciente con Id {query.Id} no encontrado.");
            }

            var response = new GetPacienteResponse
            {
                ApellidoPaterno = result.ApellidoPaterno,
                ApellidoMaterno = result.ApellidoMaterno,
                Nombres = result.Nombres,
                Correo = result.Correo,
                DocumentoTipo = result.DocumentoIdentidad.Tipo,
                DocumentoNumero = result.DocumentoIdentidad.Numero,
                CelularCodigoPais = result.NumeroCelular.CodigoPais,
                CelularNumero = result.NumeroCelular.Numero
            };

            return Result.Success(response);
        }
    }
}
