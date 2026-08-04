using Microsoft.Extensions.DependencyInjection;
using Papa.CitasMedicas.Application.Common.Contract.CQRS;
using System;
using System.Collections.Generic;
using System.Text;

namespace Papa.CitasMedicas.Application.Common.Services.CQRS
{
    public class Dispatcher : IDispatcher
    {
        private readonly IServiceProvider _provider;

        public Dispatcher(IServiceProvider provider)
        {
            _provider = provider;
        }

        //Command
        public async Task SendAsync<TCommand>(TCommand command, CancellationToken cancellationToken = default) where TCommand : ICommand
        {
            var handler = _provider.GetRequiredService<ICommandHandler<TCommand>>();
            if (handler == null)
                throw new InvalidOperationException($"No handler registered for command type {typeof(TCommand).Name}");

            //Validator
            var validators = _provider.GetService<IEnumerable<IValidator<TCommand>>>() ?? Enumerable.Empty<IValidator<TCommand>>();
            if (validators.Any())
            {
                var errors = new List<string>();
                foreach (var validator in validators)
                {
                    var result = await validator.ValidateAsync(command, cancellationToken);
                    if (!result.IsValid)
                    {
                        errors.AddRange(result.Errors.Select(e => $"{e.PropertyName}: {e.Message}"));
                    }
                }

                if (errors.Any())
                {
                    throw new InvalidOperationException($"Validation failed: {string.Join(", ", errors)}");
                }
            }

            await handler.HandlerAsync(command, cancellationToken);
        }

        public async Task<TResult> SendAsync<TCommand, TResult>(TCommand command, CancellationToken cancellationToken = default) where TCommand : ICommand<TResult>
        {
            var handler = _provider.GetRequiredService<ICommandHandler<TCommand, TResult>>();
            if (handler == null)
                throw new InvalidOperationException($"No handler registered for command type {typeof(TCommand).Name}");

            //Validator
            var behavior = _provider.GetService<IEnumerable<IPipelineBehavior<TCommand, TResult>>>()?.ToArray() ?? Enumerable.Empty<IPipelineBehavior<TCommand, TResult>>();

            RequestHandlerDelegate<TResult> handlerDelegate = () => handler.HandlerAsync(command, cancellationToken);

            var pipeline = behavior.Reverse().Aggregate(handlerDelegate, (next, behavior) =>
            {
                return () => behavior.HandlerAsync(command, cancellationToken, next);
            });

            return await pipeline();
        }

        //Query
        public async Task<TResult> QueryAsync<TQuery, TResult>(TQuery query, CancellationToken cancellationToken = default) where TQuery : IQuery<TResult>
        {
            var handler = _provider.GetRequiredService<IQueryHandler<TQuery, TResult>>();
            if (handler == null)
                throw new InvalidOperationException($"No handler registered for query type {typeof(TQuery).Name}");

            //Validator
            var behavior = _provider.GetService<IEnumerable<IPipelineBehavior<TQuery, TResult>>>()?.ToArray() ?? Enumerable.Empty<IPipelineBehavior<TQuery, TResult>>();

            RequestHandlerDelegate<TResult> handlerDelegate = () => handler.HandleAsync(query, cancellationToken);

            var pipeline = behavior.Reverse().Aggregate(handlerDelegate, (next, behavior) =>
            {
                return () => behavior.HandlerAsync(query, cancellationToken, next);
            });

            return await pipeline();
        }
    }
}
