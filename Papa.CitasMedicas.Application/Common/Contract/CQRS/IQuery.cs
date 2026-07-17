using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Common.Contract.CQRS
{
    public interface IQuery<TResult> { }

    public interface IQueryHandler<TQuery, TResult> where TQuery : IQuery<TResult>
    {
        Task<TResult> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
    }
}
