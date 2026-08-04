using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Common.Contract.CQRS
{
    public delegate Task<TResult> RequestHandlerDelegate<TResult>();

    public interface IPipelineBehavior<TRequest, TResponse>
    {
        Task<TResponse> HandlerAsync(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next);
    }

}
