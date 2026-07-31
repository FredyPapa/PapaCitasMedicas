using Papa.CitasMedicas.Application.Common.Model.Auth;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Common.Contract.Services.Auth
{
    public interface IUserService
    {
        Task<Result> CreateAsync(User user);
    }
}
