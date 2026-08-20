using System.Net;
using System.Text.Json;
using LoReg.Application.Common;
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
            catch(ResultException ex)
            {
                await WriteResponseAsync(context, MapStatusCode(ex.Code), BaseResponse.FailResponse(ex.Message));
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Gozlenilmez xeta bas verdi");
                await WriteResponseAsync(context, HttpStatusCode.InternalServerError, BaseResponse.FailResponse("Daxili server xətası baş verdi."));
            }
        }

        private static HttpStatusCode MapStatusCode(ErrorCode code) => code switch
        {
            ErrorCode.UserAlreadyExists => HttpStatusCode.Conflict,
            ErrorCode.UserNameAlreadyExists => HttpStatusCode.Conflict,
            ErrorCode.InvalidCredentials => HttpStatusCode.Unauthorized,
            ErrorCode.AccountLockedOut => HttpStatusCode.Unauthorized,
            ErrorCode.InvalidRefreshToken => HttpStatusCode.Unauthorized,   
            ErrorCode.RefreshTokenReuse => HttpStatusCode.Unauthorized,   
            ErrorCode.InvalidResetToken => HttpStatusCode.BadRequest,   
            ErrorCode.ValidationError => HttpStatusCode.BadRequest,   
            ErrorCode.NotFound => HttpStatusCode.NotFound,
            ErrorCode.EmailNotConfirmed => HttpStatusCode.Forbidden, //403
            ErrorCode.EmailAlreadyConfirmed => HttpStatusCode.BadRequest,
            ErrorCode.InvalidConfirmationToken => HttpStatusCode.BadRequest, 
            _ => HttpStatusCode.BadRequest,
        };

        private static Task WriteResponseAsync(HttpContext context, HttpStatusCode statusCode, object response)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;
            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }

    }
}
