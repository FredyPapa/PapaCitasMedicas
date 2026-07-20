using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Papa.CitasMedicas.Application.Common.Contract.Services;
using Papa.CitasMedicas.Application.Common.DTO;
using Papa.CitasMedicas.Application.Features.Citas.Create;
using Papa.CitasMedicas.Application.Features.Citas.Delete;
using Papa.CitasMedicas.Application.Features.Citas.GetById;
using Papa.CitasMedicas.Application.Features.Citas.GetById.DTO;
using Papa.CitasMedicas.Application.Features.Citas.List;
using Papa.CitasMedicas.Application.Features.Citas.List.DTO;
using Papa.CitasMedicas.Application.Features.Citas.Update;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CitasController : BaseController
    {
        private readonly IDispatcher _dispatcher;

        public CitasController(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreateCitaCommand command)
        {
            var result = await _dispatcher.SendAsync<CreateCitaCommand, Result<Guid>>(command);
            return HandleResult(result);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] UpdateCitaCommand command)
        {
            var result = await _dispatcher.SendAsync<UpdateCitaCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetByIdCitaQuery query)
        {
            var result = await _dispatcher.QueryAsync<GetByIdCitaQuery, Result<GetCitaResponse>>(query);
            return HandleResult(result);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] DeleteCitaCommand command)
        {
            var result = await _dispatcher.SendAsync<DeleteCitaCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpGet("List")]
        public async Task<IActionResult> GetList([FromQuery] ListCitasQuery query)
        {
            var result = await _dispatcher.QueryAsync<ListCitasQuery, Result<PagedResponse<ListCitasResponse>>>(query);
            return HandleResult(result);
        }
    }
}
