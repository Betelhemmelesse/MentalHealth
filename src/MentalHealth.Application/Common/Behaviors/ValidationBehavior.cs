using FluentValidation;
using MediatR;
using MentalHealth.Application.Common.Exceptions;

namespace MentalHealth.Application.Common.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);

        var validationResults =
            await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults.SelectMany(result => result.Errors)
            .Where(f => f != null)
            .ToList();

        if (failures.Count != 0)
        {
            var messages = failures.Select(f =>
                    string.IsNullOrWhiteSpace(f.PropertyName) ? f.ErrorMessage : $"{f.PropertyName}: {f.ErrorMessage}")
                .ToList();

            throw new RequestValidationException(messages);
        }

        return await next();
    }
}
