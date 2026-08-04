using Papa.CitasMedicas.Application.Common.Contract.Services.Persistence;
using Papa.CitasMedicas.Domain.Common;
using Papa.CitasMedicas.Infraestructure.Configurations.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Infraestructure.Services
{
    public sealed class UnitOfWork : IUnitOfWork
    {
        private readonly CitasMedicasDbContext _context;
        private readonly DomainEventDispatcher _dispatcher;

        public UnitOfWork(CitasMedicasDbContext context, DomainEventDispatcher dispatcher)
        {
            _context = context;
            _dispatcher = dispatcher;
        }

        public async Task<Result<int>> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var eventResult = await _dispatcher.DispatcherEventAsync(_context);

            if (eventResult.IsFailure)
            {
                return Result.Failure<int>(eventResult.Errors!);
            }

            var changes = await _context.SaveChangesAsync(cancellationToken);
            return Result.Success(changes);

        }
    }
}
