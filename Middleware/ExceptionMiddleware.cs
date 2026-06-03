using System.Net;
using System.Text.Json;

namespace pakyvalniMaterialuApi.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                // Передаємо запит далі по конвеєру (до контролера)
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                // Якщо десь вибухнула помилка — ловимо її тут
                _logger.LogError($"Щось пішло не так: {ex}");
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError; // 500

            // Формуємо акуратну відповідь для фронтенду
            var response = new
            {
                statusCode = context.Response.StatusCode,
                message = "На сервері сталася непередбачувана помилка. Наші фахівці вже працюють над цим!",
                details = exception.Message // Можна прибрати на продакшені, але для розробки корисно
            };

            var jsonOptions = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            return context.Response.WriteAsync(JsonSerializer.Serialize(response, jsonOptions));
        }
    }
}