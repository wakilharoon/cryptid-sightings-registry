using CryptidRegistry.Domain.Sightings;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CryptidRegistry.Api.Infrastructure;

public sealed class DomainExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (statusCode, title) = exception switch
        {
            InvalidStateTransitionException => (StatusCodes.Status409Conflict, "Invalid state transition"),
            DbUpdateConcurrencyException => (StatusCodes.Status412PreconditionFailed, "Precondition failed"),
            BadHttpRequestException => (StatusCodes.Status400BadRequest, "Malformed request"),
            ArgumentException => (StatusCodes.Status422UnprocessableEntity, "Invalid request"),
            _ => (0, string.Empty)
        };

        if (statusCode == 0)
            return false;

        httpContext.Response.StatusCode = statusCode;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = exception.Message
            }
        });
    }
}
