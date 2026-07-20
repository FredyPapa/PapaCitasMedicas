using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Papa.CitasMedicas.Application.Common.Contract.Services;
using Papa.CitasMedicas.Application.Common.DTO;
using Papa.CitasMedicas.Application.Features.Pagos.Create;
using Papa.CitasMedicas.Application.Features.Pagos.Delete;
using Papa.CitasMedicas.Application.Features.Pagos.GetById;
using Papa.CitasMedicas.Application.Features.Pagos.GetById.DTO;
using Papa.CitasMedicas.Application.Features.Pagos.List;
using Papa.CitasMedicas.Application.Features.Pagos.List.DTO;
using Papa.CitasMedicas.Application.Features.Pagos.Update;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Threading.Tasks;

namespace Papa.CitasMedicas.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagosController : BaseController
    {
        private readonly IDispatcher _dispatcher;

        public PagosController(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CreatePagoCommand command)
        {
            var result = await _dispatcher.SendAsync<CreatePagoCommand, Result<Guid>>(command);
            return HandleResult(result);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] UpdatePagoCommand command)
        {
            var result = await _dispatcher.SendAsync<UpdatePagoCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] GetByIdPagoQuery query)
        {
            var result = await _dispatcher.QueryAsync<GetByIdPagoQuery, Result<GetPagoResponse>>(query);
            return HandleResult(result);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] DeletePagoCommand command)
        {
            var result = await _dispatcher.SendAsync<DeletePagoCommand, Result>(command);
            return HandleResult(result);
        }

        [HttpGet("List")]
        public async Task<IActionResult> GetList([FromQuery] ListPagosQuery query)
        {
            var result = await _dispatcher.QueryAsync<ListPagosQuery, Result<PagedResponse<ListPagosResponse>>>(query);
            return HandleResult(result);
        }
    }
}
