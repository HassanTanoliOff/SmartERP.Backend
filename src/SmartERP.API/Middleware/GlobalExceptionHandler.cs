using Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace SmartERP.API.Middleware;

/// <summary>
/// Converts exceptions thrown by application services into one consistent HTTP error format.
/// HTTP status codes belong here, not in the Application project.
/// </summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        // Keep full details in server logs, but never expose stack traces or database details.
        _logger.LogError(
            exception,
            "Unhandled exception. TraceId: {TraceId}",
            httpContext.TraceIdentifier
        );

        var problem = CreateProblemDetails(httpContext, exception);
        httpContext.Response.StatusCode =
            problem.Status ?? StatusCodes.Status500InternalServerError;

        httpContext.Response.ContentType = "application/problem+json";

        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }

    private static ProblemDetails CreateProblemDetails(HttpContext httpContext, Exception exception)
    {
        // These mappings are the boundary between application errors and HTTP errors.
        // Services throw exceptions; only the API project chooses status codes.
        var problem = exception switch
        {
            RequestValidationException validation => new ProblemDetails
            {
                Title = "Validation failed",
                Detail = validation.Message,
                Status = StatusCodes.Status422UnprocessableEntity,
            },
            InvalidCredentialsException credentials => new ProblemDetails
            {
                Title = "Unauthorized",
                Detail = credentials.Message,
                Status = StatusCodes.Status401Unauthorized,
            },
            KeyNotFoundException notFound => new ProblemDetails
            {
                Title = "Resource not found",
                Detail = notFound.Message,
                Status = StatusCodes.Status404NotFound,
            },
            InvalidOperationException conflict => new ProblemDetails
            {
                Title = "Conflict",
                Detail = conflict.Message,
                Status = StatusCodes.Status409Conflict,
            },
            DuplicateEmailException duplicate => new ProblemDetails()
            {
                Title = "Duplicate resource",
                Detail = duplicate.Message,
                Status = StatusCodes.Status409Conflict,
            },
            UserCreationException creation => new ProblemDetails()
            {
                Title = "Bad request",
                Detail = creation.Message,
                Status = StatusCodes.Status400BadRequest,
            },
            _ => new ProblemDetails
            {
                Title = "Internal server error",
                Detail = "An unexpected error occurred.",
                Status = StatusCodes.Status500InternalServerError,
            },
        };

        problem.Type =
            "https://api.smarterp/errors/" + problem.Title!.ToLowerInvariant().Replace(' ', '-');
        problem.Instance = httpContext.Request.Path;
        problem.Extensions["traceId"] = httpContext.TraceIdentifier;

        if (exception is RequestValidationException validationException)
        {
            // Field-specific messages let clients display errors beside input fields.
            problem.Extensions["errors"] = validationException.Errors;
        }

        return problem;
    }
}
