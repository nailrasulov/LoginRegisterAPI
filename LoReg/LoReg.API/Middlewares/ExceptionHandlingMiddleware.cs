using System.Net;
using System.Text.Json;
using LoReg.Domain.Exceptions;

namespace LoReg.API.Middlewares
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;
        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Gozlenilmez xeta bas verdi");
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var (statusCode, message) = exception switch 
            {
                UserAlreadyExistsException => (HttpStatusCode.Conflict, exception.Message),
                UsernameAlreadyExistsException => (HttpStatusCode.Conflict, exception.Message),
                InvalidCredentialsException => (HttpStatusCode.Unauthorized, exception.Message),
                AccountLockedOutException => (HttpStatusCode.Unauthorized, exception.Message),
                InvalidRefreshTokenException => (HttpStatusCode.BadRequest, exception.Message),
                RefreshTokenReuseException => (HttpStatusCode.Unauthorized, exception.Message),
                ArgumentException => (HttpStatusCode.BadRequest, exception.Message),  
                _ => (HttpStatusCode.InternalServerError, "Daxili server xetasi bas verdi")
            };

            context.Response.ContentType = "application/json";  
            context.Response.StatusCode = (int)statusCode;

            var result = JsonSerializer.Serialize(new { error = message });
            return context.Response.WriteAsync(result); 

        }

    }
}
