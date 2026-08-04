using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Application.Features.Auth.Login.DTO;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Features.Auth.Login
{
    public record LoginQuery(string userName, string password) : IQuery<Result<LoginResponse>>;
}
