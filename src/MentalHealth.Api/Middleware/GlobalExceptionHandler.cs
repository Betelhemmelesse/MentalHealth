using System.Net;
using FluentValidation;
using MentalHealth.Application.Common.Exceptions;
using MentalHealth.Domain.Common;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace MentalHealth.Api.Middleware;

public sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);

        var (statusCode, title, detail, errors) = MapException(exception);

        var problem = new ProblemDetails
        {
            Title = title,
            Detail = detail,
            Status = statusCode,
            Type = $"https://httpstatuses.com/{statusCode}",
            Instance = httpContext.Request.Path
        };

        if (errors is not null)
        {
            problem.Extensions["errors"] = errors;
        }

        httpContext.Response.StatusCode = statusCode;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);

        return true;
    }

    private static (int StatusCode, string Title, string Detail, IReadOnlyCollection<string>? Errors) MapException(
        Exception exception)
    {
        return exception switch
        {
            RequestValidationException ex => ((int)HttpStatusCode.BadRequest, "Validation failed", ex.Message,
                ex.Failures),
            ValidationException ex => ((int)HttpStatusCode.BadRequest, "Validation failed", ex.Message,
                ex.Errors.Select(e => e.ErrorMessage).ToArray()),
            DomainException ex => ((int)HttpStatusCode.BadRequest, "Domain rule violation", ex.Message, null),
            InvalidOperationException ex => ((int)HttpStatusCode.BadRequest, "Invalid operation", ex.Message, null),
            ResourceNotFoundException ex => ((int)HttpStatusCode.NotFound, "Resource not found", ex.Message, null),
            ForbiddenAccessException ex => ((int)HttpStatusCode.Forbidden, "Forbidden", ex.Message, null),
            _ => ((int)HttpStatusCode.InternalServerError, "Server error",
                "An unexpected error occurred while processing the request.", null)
        };
    }
}
