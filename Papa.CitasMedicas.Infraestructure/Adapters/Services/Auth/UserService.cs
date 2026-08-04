using Mapster;
using Microsoft.AspNetCore.Identity;
using Papa.CitasMedicas.Application.Common.Contract.Services.Auth;
using Papa.CitasMedicas.Application.Common.Model.Auth;
using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Infraestructure.Configurations.Authentication.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Infraestructure.Adapters.Services.Auth
{
    public class UserService : IUserService
    {
        private readonly UserManager<UserIdentity> _userManager;

        public UserService(UserManager<UserIdentity> userManager)
        {
            _userManager = userManager;
        }

        public async Task<Result> CreateAsync(User user)
        {
            var userIdentidy = user.Adapt<UserIdentity>();
            var response = await _userManager.CreateAsync(userIdentidy, user.PasswordHash);
            if (response.Succeeded) await _userManager.AddToRoleAsync(userIdentidy, user.Role);

            return response.Succeeded ? Result.Success() : Result.Failure(response.Errors.Select(e => e.Description));
        }

        public async Task<Result<User>> FindByUserNameAsync(string userName)
        {
            var result = await _userManager.FindByNameAsync(userName);

            if (result is null) return Result.Failure<User>("Usuario no encontrado");

            var role = await _userManager.GetRolesAsync(result);

            var user = User.Crear(
                result.UserName!,
                result.PasswordHash!,
                result.PacienteFullName,
                result.Email!,
                result.PacienteId,
                result.Id,
                role.First());

            return Result.Success(user.Value!);
        }

        public async Task<bool> CheckPasswordAsync(User user, string password)
        {
            var result = user.Adapt<UserIdentity>();
            return await _userManager.CheckPasswordAsync(result, password);
        }
    }
}
