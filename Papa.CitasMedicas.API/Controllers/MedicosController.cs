using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Papa.CitasMedicas.Application.Common.Contract.Services;
using Papa.CitasMedicas.Application.Common.DTO;
using Papa.CitasMedicas.Application.Features.Medicos.Create;
using Papa.CitasMedicas.Application.Features.Medicos.Delete;
using Papa.CitasMedicas.Application.Features.Medicos.GetById;
using Papa.CitasMedicas.Application.Features.Medicos.GetById.DTO;
using Papa.CitasMedicas.Application.Features.Medicos.List;
using Papa.CitasMedicas.Application.Features.Medicos.List.DTO;
using Papa.CitasMedicas.Application.Features.Medicos.Update;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MedicosController : BaseController
    {
        private readonly IDispatcher _dispatcher;

        public MedicosController(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateMedicoCommand command)
        {
            var result = await _dispatcher.SendAsync<CreateMedicoCommand, Result<Guid>>(command);
            return HandleResult(result);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] UpdateMedicoCommand command)
        {
            var result = await _dispatcher.SendAsync<UpdateMedicoCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetByIdMedicoQuery query)
        {
            var result = await _dispatcher.QueryAsync<GetByIdMedicoQuery, Result<GetMedicoResponse>>(query);
            return HandleResult(result);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] DeleteMedicoCommand command)
        {
            var result = await _dispatcher.SendAsync<DeleteMedicoCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpGet("List")]
        public async Task<IActionResult> GetList([FromQuery] ListMedicosQuery query)
        {
            var result = await _dispatcher.QueryAsync<ListMedicosQuery, Result<PagedResponse<ListMedicosResponse>>>(query);
            return HandleResult(result);
        }
    }
}
