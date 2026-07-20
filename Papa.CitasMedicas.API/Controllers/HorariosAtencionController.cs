using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Papa.CitasMedicas.Application.Common.Contract.Services;
using Papa.CitasMedicas.Application.Common.DTO;
using Papa.CitasMedicas.Application.Features.HorariosAtencion.Create;
using Papa.CitasMedicas.Application.Features.HorariosAtencion.Delete;
using Papa.CitasMedicas.Application.Features.HorariosAtencion.GetById;
using Papa.CitasMedicas.Application.Features.HorariosAtencion.GetById.DTO;
using Papa.CitasMedicas.Application.Features.HorariosAtencion.List;
using Papa.CitasMedicas.Application.Features.HorariosAtencion.List.DTO;
using Papa.CitasMedicas.Application.Features.HorariosAtencion.Update;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HorariosAtencionController : BaseController
    {
        private readonly IDispatcher _dispatcher;

        public HorariosAtencionController(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateHorarioAtencionCommand command)
        {
            var result = await _dispatcher.SendAsync<CreateHorarioAtencionCommand, Result<Guid>>(command);
            return HandleResult(result);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] UpdateHorarioAtencionCommand command)
        {
            var result = await _dispatcher.SendAsync<UpdateHorarioAtencionCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetByIdHorarioAtencionQuery query)
        {
            var result = await _dispatcher.QueryAsync<GetByIdHorarioAtencionQuery, Result<GetHorarioAtencionResponse>>(query);
            return HandleResult(result);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] DeleteHorarioAtencionCommand command)
        {
            var result = await _dispatcher.SendAsync<DeleteHorarioAtencionCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpGet("List")]
        public async Task<IActionResult> GetList([FromQuery] ListHorariosAtencionQuery query)
        {
            var result = await _dispatcher.QueryAsync<ListHorariosAtencionQuery, Result<PagedResponse<ListHorariosAtencionResponse>>>(query);
            return HandleResult(result);
        }
    }
}
