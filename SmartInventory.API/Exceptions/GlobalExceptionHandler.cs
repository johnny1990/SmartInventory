using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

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
            // Handle FluentValidation errors.
            if (exception is ValidationException validationException)
            {
                _logger.LogWarning(
                    exception,
                    "Request validation failed.");

                var errors = validationException.Errors
                    .GroupBy(x => x.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group
                            .Select(x => x.ErrorMessage)
                            .ToArray());

                var validationDetails = new ValidationProblemDetails(errors)
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Validation failed",
                    Detail = "One or more validation errors occurred."
                };

                httpContext.Response.StatusCode =
                    StatusCodes.Status400BadRequest;

                await httpContext.Response.WriteAsJsonAsync(
                    validationDetails,
                    cancellationToken);

                return true;
            }

            // Handle optimistic concurrency conflicts.
            if (exception is DbUpdateConcurrencyException)
            {
                _logger.LogWarning(
                    exception,
                    "A database concurrency conflict occurred.");

                var conflictDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Concurrency conflict",
                    Detail = "The product was modified by another request. Please reload and try again."
                };

                httpContext.Response.StatusCode =
                    StatusCodes.Status409Conflict;

                await httpContext.Response.WriteAsJsonAsync(
                    conflictDetails,
                    cancellationToken);

                return true;
            }

            // Handle database unique constraint violations.
            if (exception is DbUpdateException dbUpdateException &&
                dbUpdateException.InnerException is SqlException sqlException &&
                (sqlException.Number == 2601 ||
                 sqlException.Number == 2627))
            {
                _logger.LogWarning(
                    exception,
                    "A database unique constraint violation occurred.");

                var conflictDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Conflict",
                    Detail = "A record with the same unique value already exists."
                };

                httpContext.Response.StatusCode =
                    StatusCodes.Status409Conflict;

                await httpContext.Response.WriteAsJsonAsync(
                    conflictDetails,
                    cancellationToken);

                return true;
            }

            // Log remaining exceptions.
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