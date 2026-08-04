using Microsoft.Extensions.DependencyInjection;
using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using Papa.CitasMedicas.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Common.Services.CQRS
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TResponse : class
    {
        private readonly IEnumerable<IValidator<TRequest>> _validator;

        public ValidationBehavior(IServiceProvider provider)
        {
            _validator = provider.GetService<IEnumerable<IValidator<TRequest>>>() ?? new List<IValidator<TRequest>>();
        }

        public async Task<TResponse> HandlerAsync(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
        {
            //Validamos si hay errores
            if (_validator.Any())
            {
                var errors = new List<string>();

                //Obtenemos los errores de validación
                foreach (var validator in _validator)
                {
                    var result = await validator.ValidateAsync(request, cancellationToken);
                    if (!result.IsValid)
                    {
                        errors.AddRange(result.Errors.Select(e => $"{e.PropertyName}: {e.Message}"));
                    }
                }

                //Si hay errores, retornamos un resultado de error
                if (errors.Any())
                {
                    //Si es de tipo Resultado simple retornamos el TResponse con los errores
                    if (typeof(TResponse) == typeof(Result))
                    {
                        return (TResponse)(object)Result.Failure(errors);
                    }

                    //Si es de tipo Resultado genérico (Result<T>) retornamos el TResponse con los errores
                    if (typeof(TResponse).IsGenericType && typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
                    {
                        var genericArg = typeof(TResponse).GetGenericArguments()[0];

                        var failureMethod = typeof(Result)
                            .GetMethods()
                            .First(x =>
                                x.Name == nameof(Result.Failure) &&
                                x.IsGenericMethodDefinition &&
                                x.GetParameters().Length == 1 &&
                                x.GetParameters()[0].ParameterType == typeof(IEnumerable<string>)
                            );

                        var genericFailure = failureMethod.MakeGenericMethod(genericArg);

                        var result = genericFailure.Invoke(null, new object[]
                        {
                            errors
                        });

                        return (TResponse)(object)result!;
                    }
                }
            }

            return await next();
        }
    }
}
