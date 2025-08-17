using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Serilog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ValidationException = FluentValidation.ValidationException;

namespace Erx.Verification.Application.PipelineBehaviors
{
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken, RequestHandlerDelegate<TResponse> next)
        {
            var failures = new List<ValidationFailure>();

            foreach (var validator in _validators)
            {
                try
                {
                    var results = await validator.ValidateAsync(request, cancellationToken);
                    if (!results.Errors.Any())
                    {
                        continue;
                    }

                    Log.Information("Validation failed with {ValidatorType} for {RequestType}. Errors: {@ValidationErrors}", validator.GetType().Name, typeof(TRequest).Name, results.Errors);
                    failures.AddRange(results.Errors);
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "Exception occurred during validation with {ValidatorType} for {RequestType}", validator.GetType().Name, typeof(TRequest).Name);
                    throw;
                }
            }

            if (failures.Any())
            {
                Log.Information("Validation failed for {RequestType} with {FailureCount} errors. Throwing ValidationException.", typeof(TRequest).Name, failures.Count);
                throw new ValidationException(failures);
            }

            return await next();
        }
    }
}
