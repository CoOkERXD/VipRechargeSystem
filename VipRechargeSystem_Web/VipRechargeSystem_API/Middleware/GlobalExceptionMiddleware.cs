using System.Net;
using System.Text.Json;
using VipRechargeSystem_Common.HttpResponseMsg;

namespace VipRechargeSystem_API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            this._next = next;
            this._logger = logger;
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
        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            _logger.LogError(exception, "发生未处理的异常：{Message}", exception.Message);

            var response = context.Response;
            response.ContentType = "application/json";

            var statusCode = HttpStatusCode.InternalServerError;
            var message = "服务器内部错误，请稍后重试。";

            if (exception is ArgumentException)
            {
                statusCode = HttpStatusCode.BadRequest; 
                message = exception.Message;
            }

            response.StatusCode = (int)statusCode;

            var result = new HttpResponseMsg()
            {
                Data = null,
                Msg = message,
                StatusCode = (int)statusCode
            };

            var json = JsonSerializer.Serialize(result);
            return response.WriteAsJsonAsync(result);
        }
    }
}
