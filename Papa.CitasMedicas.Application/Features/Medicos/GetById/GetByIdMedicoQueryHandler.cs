using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Repositories;
using Papa.CitasMedicas.Application.Features.Medicos.GetById.DTO;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.Application.Features.Medicos.GetById
{
    public class GetByIdMedicoQueryHandler : IQueryHandler<GetByIdMedicoQuery, Result<GetMedicoResponse>>
    {
        private readonly IMedicoRepository _repository;

        public GetByIdMedicoQueryHandler(IMedicoRepository repository)
        {
            _repository = repository;
        }

        public async Task<Result<GetMedicoResponse>> HandleAsync(GetByIdMedicoQuery query, CancellationToken cancellationToken = default)
        {
            var result = await _repository.GetByIdAsync(query.Id);

            if (result == null)
            {
                return Result.Failure<GetMedicoResponse>($"Médico con Id {query.Id} no encontrado.");
            }

            var response = new GetMedicoResponse
            {
                Id = result.Id,
                ApellidoPaterno = result.ApellidoPaterno,
                ApellidoMaterno = result.ApellidoMaterno,
                Nombres = result.Nombres,
                DocumentoTipo = result.DocumentoIdentidad.Tipo,
                DocumentoNumero = result.DocumentoIdentidad.Numero,
                EspecialidadId = result.EspecialidadId
            };

            return Result.Success(response);
        }
    }
}
