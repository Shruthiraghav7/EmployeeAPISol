using System.Net;
using System.Text.Json;

namespace EmployeeAPI.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(ILogger<ExceptionMiddleware> logger, RequestDelegate next)
        {
            _next = next;
            _logger = logger; 

        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, ex.Message);
                context.Response.ContentType="application/JsonCommentHandling";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;


                var respoonse = new
                {
                    Message = "Something went wrong",
                    Statuscode = context.Response.StatusCode,
                    Error = ex.Message
                };
                var jsonres = JsonSerializer.Serialize(respoonse);
                await context.Response.WriteAsync(jsonres);


            }
        }
    }
}
