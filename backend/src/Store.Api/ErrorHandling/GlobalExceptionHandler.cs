using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Store.Application.Common;
using Store.Domain.Common;

namespace Store.Api.ErrorHandling;

/// <summary>Turns exceptions into RFC 9457 problem responses, so controllers never need try/catch.</summary>
internal sealed class GlobalExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, title) = Classify(exception);
        if (status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception while processing {Path}", httpContext.Request.Path);
        }

        httpContext.Response.StatusCode = status;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                // Internal error details are never sent to the client.
                Detail = status == StatusCodes.Status500InternalServerError ? null : exception.Message,
            },
        });
    }

    private static (int Status, string Title) Classify(Exception exception) => exception switch
    {
        DomainException => (StatusCodes.Status400BadRequest, "The request breaks a business rule."),
        NotFoundException => (StatusCodes.Status404NotFound, "Not found."),
        ConflictException => (StatusCodes.Status409Conflict, "Conflict."),
        InvalidCredentialsException or UnauthenticatedException => (StatusCodes.Status401Unauthorized, "Unauthorized."),
        _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred."),
    };
}
