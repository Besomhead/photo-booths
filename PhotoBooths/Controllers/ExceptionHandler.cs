using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using PhotoBooths.Exceptions;
using System.Net;

namespace PhotoBooths.Controllers
{
    public class ExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<ExceptionHandler> _logger;

        public ExceptionHandler(ILogger<ExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            HttpStatusCode statusCode;
            string title;
            string detail;

            if (exception is ArgumentException)
            {
                title = "Invalid input data";
                statusCode = HttpStatusCode.BadRequest;
                detail = exception.Message;
                _logger.LogWarning("Bad request: {Message}", exception.Message);
            }
            else if (exception is NotFoundException)
            {
                title = "Resource not found";
                statusCode = HttpStatusCode.NotFound;
                detail = "The requested resource was not found";
                _logger.LogWarning("Resource not found: {Message}", exception.Message);
            }
            else if (exception is UnauthorizedException)
            {
                title = "Authentication failed";
                statusCode = HttpStatusCode.Unauthorized;
                detail = "Invalid credentials provided";
                _logger.LogWarning("Authentication failed for request from {RemoteIpAddress}",
                    httpContext.Connection.RemoteIpAddress);
            }
            else if (exception is ForbiddenException)
            {
                title = "Access denied";
                statusCode = HttpStatusCode.Forbidden;
                detail = "You do not have permission to access this resource";
                _logger.LogWarning("Forbidden access attempt from {RemoteIpAddress} to {Path}",
                    httpContext.Connection.RemoteIpAddress, httpContext.Request.Path);
            }
            else if (exception is SecurityTokenException || exception is InvalidOperationException && exception.Message.Contains("token"))
            {
                title = "Invalid token";
                statusCode = HttpStatusCode.Unauthorized;
                detail = "The provided token is invalid or expired";
                _logger.LogWarning("Invalid token provided from {RemoteIpAddress}",
                    httpContext.Connection.RemoteIpAddress);
            }
            else
            {
                title = "An error occurred";
                statusCode = HttpStatusCode.InternalServerError;
                detail = "An unexpected error occurred while processing your request";
                _logger.LogError(exception, "Unhandled exception occurred");
            }

            var details = new ProblemDetails
            {
                Status = (int)statusCode,
                Type = exception.GetType().Name,
                Title = title,
                Detail = detail
            };

            httpContext.Response.StatusCode = (int)statusCode;

            await httpContext
                .Response
                .WriteAsJsonAsync(details, cancellationToken);

            return true;
        }
    }
}
