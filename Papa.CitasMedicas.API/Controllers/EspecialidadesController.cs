using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Papa.CitasMedicas.Application.Common.Contract.Services;
using Papa.CitasMedicas.Application.Common.DTO;
using Papa.CitasMedicas.Application.Features.Especialidades.Create;
using Papa.CitasMedicas.Application.Features.Especialidades.Delete;
using Papa.CitasMedicas.Application.Features.Especialidades.GetById;
using Papa.CitasMedicas.Application.Features.Especialidades.GetById.DTO;
using Papa.CitasMedicas.Application.Features.Especialidades.List;
using Papa.CitasMedicas.Application.Features.Especialidades.List.DTO;
using Papa.CitasMedicas.Application.Features.Especialidades.Update;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EspecialidadesController : BaseController
    {
        private readonly IDispatcher _dispatcher;

        public EspecialidadesController(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateEspecialidadCommand command)
        {
            var result = await _dispatcher.SendAsync<CreateEspecialidadCommand, Result<Guid>>(command);
            return HandleResult(result);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] UpdateEspecialidadCommand command)
        {
            var result = await _dispatcher.SendAsync<UpdateEspecialidadCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetByIdEspecialidadQuery query)
        {
            var result = await _dispatcher.QueryAsync<GetByIdEspecialidadQuery, Result<GetEspecialidadResponse>>(query);
            return HandleResult(result);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] DeleteEspecialidadCommand command)
        {
            var result = await _dispatcher.SendAsync<DeleteEspecialidadCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpGet("List")]
        public async Task<IActionResult> GetList([FromQuery] ListEspecialidadesQuery query)
        {
            var result = await _dispatcher.QueryAsync<ListEspecialidadesQuery, Result<PagedResponse<ListEspecialidadesResponse>>>(query);
            return HandleResult(result);
        }
    }
}
