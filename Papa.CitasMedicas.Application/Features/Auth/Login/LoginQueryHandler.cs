using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Common.Contract.Services.Auth;
using Papa.CitasMedicas.Application.Features.Auth.Login.DTO;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Features.Auth.Login
{
    public class LoginQueryHandler : IQueryHandler<LoginQuery, Result<LoginResponse>>
    {
        private readonly IUserService _userService;
        private readonly IAuthService _authService;

        public LoginQueryHandler(IUserService userService, IAuthService authService)
        {
            _userService = userService;
            _authService = authService;
        }
        
        public async Task<Result<LoginResponse>> HandleAsync(LoginQuery query, CancellationToken cancellationToken = default)
        {
            //validación del usuario
            var user = await _userService.FindByUserNameAsync(query.userName);
            if (user.IsFailure)
                return Result.Failure<LoginResponse>(user.Message!);

            //validación de la contraseña
            var password = await _userService.CheckPasswordAsync(user.Value!, query.password);
            if (!password)
                return Result.Failure<LoginResponse>("Las credenciales no son válidas");

            //crear token
            var token = _authService.GenerateToken(user.Value!);

            return Result.Success(new LoginResponse
            {
                FullName = user.Value!.PacienteFullName,
                Role = user.Value!.Role,
                AccessToken = token
            });
        }
    }
}
