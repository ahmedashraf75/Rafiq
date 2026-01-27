using Rafiq.Application.Common.Exceptions;
using Rafiq.Application.DTOs.Survey;
using System.Net;
using System.Text.Json;

namespace Rafiq.API.Middleware
{
    /// <summary>
    /// Global exception handling middleware
    /// Catches all unhandled exceptions and returns appropriate HTTP responses
    /// </summary>
    public class CustomExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<CustomExceptionMiddleware> _logger;
        private readonly IHostEnvironment _environment;

        public CustomExceptionMiddleware(
            RequestDelegate next,
            ILogger<CustomExceptionMiddleware> logger,
            IHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Determine status code and response based on exception type
            var (statusCode, response) = exception switch
            {
                // Survey validation errors (frequency rule, etc.)
                SurveyValidationException sve => (
                    HttpStatusCode.BadRequest,
                    (object)sve.ValidationError
                ),
                
                // Resource not found (ONLY NotFoundException maps to 404)
                NotFoundException nfe => (
                    HttpStatusCode.NotFound,
                    new { Error = nfe.Message }
                ),
                
                // Argument validation errors
                ArgumentException ae => (
                    HttpStatusCode.BadRequest,
                    new { Error = ae.Message }
                ),
                
                // All other exceptions including InvalidOperationException
                _ => (
                    HttpStatusCode.InternalServerError,
                    new
                    {
                        Error = "An unexpected error occurred. Please try again later.",
                        RequestId = context.TraceIdentifier
                    }
                )
            };

            // Log exception details
            LogException(exception, statusCode, context);

            // Prepare response
            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "application/json";

            var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(jsonResponse);
        }

        private void LogException(Exception exception, HttpStatusCode statusCode, HttpContext context)
        {
            // Determine log level based on status code
            var logLevel = statusCode switch
            {
                HttpStatusCode.BadRequest => LogLevel.Warning,
                HttpStatusCode.NotFound => LogLevel.Warning,
                _ => LogLevel.Error
            };

            // Log with structured logging
            _logger.Log(
                logLevel,
                exception,
                "Exception occurred: {ExceptionType} - {Message} | Path: {Path} | Method: {Method}",
                exception.GetType().Name,
                exception.Message,
                context.Request.Path,
                context.Request.Method
            );

            // Log stack trace for 500 errors in development
            if (statusCode == HttpStatusCode.InternalServerError && _environment.IsDevelopment())
            {
                _logger.LogError("Stack Trace: {StackTrace}", exception.StackTrace);
            }
        }
    }
}
