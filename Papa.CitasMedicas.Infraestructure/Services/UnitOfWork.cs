using Papa.CitasMedicas.Application.Common.Contract.Services;
using Papa.CitasMedicas.Infraestructure.Configurations.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Infraestructure.Services
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly CitasMedicasDbContext _context;

        public UnitOfWork(CitasMedicasDbContext context)
        {
            _context = context;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
