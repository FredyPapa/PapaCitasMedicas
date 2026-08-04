using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Common.Contract.Services.Persistence
{
    public interface IUnitOfWork
    {
        Task<Result<int>> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
