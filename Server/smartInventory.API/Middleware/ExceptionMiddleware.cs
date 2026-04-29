using System.Net;
using System.Text.Json;

namespace smartInventory.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                // רישום השגיאה בטרמינל שלנו
                _logger.LogError(ex, ex.Message);

                // הגדרת התגובה שתחזור ללקוח
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                object response;

                if (_env.IsDevelopment())
                {
                    // בסביבת פיתוח אנחנו רוצים לראות הכל כולל StackTrace
                    response = new 
                    { 
                        statusCode = context.Response.StatusCode, 
                        message = ex.Message, 
                        stackTrace = ex.StackTrace?.ToString() 
                    };
                }
                else
                {
                    // בסביבה אמיתית נחזיר הודעה כללית ונקייה
                    response = new 
                    { 
                        statusCode = context.Response.StatusCode, 
                        message = "Internal Server Error" 
                    };
                }

                // המרה ל-JSON ושליחה
                var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                var json = JsonSerializer.Serialize(response, options);

                await context.Response.WriteAsync(json);
            }
        }
    }
}