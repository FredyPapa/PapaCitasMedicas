using Papa.CitasMedicas.Application.Common.Model.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Common.Contract.Services.Auth
{
    public interface IAuthService
    {
        string GenerateToken(User user);
    }
}
