using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Features.Auth.Login;
using Papa.CitasMedicas.Application.Features.Auth.Login.DTO;
using Papa.CitasMedicas.Domain.Common;

namespace Papa.CitasMedicas.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : BaseController
    {
        private readonly IDispatcher _dispatcher;

        public AuthController(IDispatcher dispatcher)
        {
            _dispatcher = dispatcher;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginQuery query)
        {
            var result = await _dispatcher.QueryAsync<LoginQuery, Result<LoginResponse>>(query);
            
            return HandleResult(result);
        }
    }
}
