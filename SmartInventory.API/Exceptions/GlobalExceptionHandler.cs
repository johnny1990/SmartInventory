using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace SmartInventory.API.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            _logger.LogError(
                exception,
                "An unexpected error occurred.");

            var (statusCode, title) = exception switch
            {
                ArgumentOutOfRangeException =>
                    (StatusCodes.Status400BadRequest, "Invalid request"),

                ArgumentException =>
                    (StatusCodes.Status400BadRequest, "Invalid request"),

                KeyNotFoundException =>
                    (StatusCodes.Status404NotFound, "Resource not found"),

                InvalidOperationException =>
                    (StatusCodes.Status409Conflict, "Conflict"),

                _ =>
                    (StatusCodes.Status500InternalServerError,
                     "Internal server error")
            };

            httpContext.Response.StatusCode = statusCode;

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = statusCode == StatusCodes.Status500InternalServerError
                    ? "An unexpected error occurred."
                    : exception.Message
            };

            await httpContext.Response.WriteAsJsonAsync(
                problemDetails,
                cancellationToken);

            return true;
        }
    }
}
