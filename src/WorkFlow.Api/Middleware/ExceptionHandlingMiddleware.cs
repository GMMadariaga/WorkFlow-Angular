using System.Net;
using System.Text.Json;
using FluentValidation;
using WorkFlow.Domain.Exceptions;

namespace WorkFlow.Api.Middleware;

/// <summary>
/// Centralized error handling. Maps domain/application exceptions
/// to appropriate HTTP status codes. No try-catch needed in controllers.
/// </summary>
public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, errors) = exception switch
        {
            ValidationException ve => (
                HttpStatusCode.BadRequest,
                "Validation failed.",
                (object)ve.Errors.Select(e => new { e.PropertyName, e.ErrorMessage })),

            DomainException de => (
                HttpStatusCode.UnprocessableEntity,
                de.Message,
                (object?)null),

            UnauthorizedAccessException => (
                HttpStatusCode.Unauthorized,
                "Unauthorized.",
                (object?)null),

            KeyNotFoundException => (
                HttpStatusCode.NotFound,
                exception.Message,
                (object?)null),

            InvalidOperationException ioe => (
                HttpStatusCode.Conflict,
                ioe.Message,
                (object?)null),

            _ => (
                HttpStatusCode.InternalServerError,
                "An unexpected error occurred.",
                (object?)null)
        };

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var response = new
        {
            status = (int)statusCode,
            message,
            errors
        };

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            }));
    }
}
