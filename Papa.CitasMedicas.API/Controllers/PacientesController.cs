using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.DTO;
using Papa.CitasMedicas.Application.Features.Pacientes.Create;
using Papa.CitasMedicas.Application.Features.Pacientes.Delete;
using Papa.CitasMedicas.Application.Features.Pacientes.GetById;
using Papa.CitasMedicas.Application.Features.Pacientes.GetById.DTO;
using Papa.CitasMedicas.Application.Features.Pacientes.List;
using Papa.CitasMedicas.Application.Features.Pacientes.List.DTO;
using Papa.CitasMedicas.Application.Features.Pacientes.Update;
using Papa.CitasMedicas.Domain.Common;

namespace Papa.CitasMedicas.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PacientesController : BaseController
    {
        private readonly IDispatcher _dispatcher;

        public PacientesController(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreatePacienteCommand command)
        {
            var result = await _dispatcher.SendAsync<CreatePacienteCommand, Result<Guid>>(command);
            return HandleResult(result);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] UpdatePacienteCommand command)
        {
            var result = await _dispatcher.SendAsync<UpdatePacienteCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetByIdPacienteQuery query)
        {
            var result = await _dispatcher.QueryAsync<GetByIdPacienteQuery, Result<GetPacienteResponse>>(query);
            return HandleResult(result);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] DeletePacienteCommand command)
        {
            var result = await _dispatcher.SendAsync<DeletePacienteCommand,Result>(command);
            return HandleResult(result);
        }

        [HttpGet("List")]
        public async Task<IActionResult> GetList([FromQuery] ListPacientesQuery query)
        {
            var result = await _dispatcher.QueryAsync<ListPacientesQuery, Result<PagedResponse<ListPacientesResponse>>>(query);
            return HandleResult(result);
        }
    }
}

