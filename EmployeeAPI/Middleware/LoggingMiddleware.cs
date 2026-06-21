using Microsoft.AspNetCore.Mvc.Filters;

namespace EmployeeAPI.Middleware
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddleware> _logger;

        public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            _logger.LogInformation($"Controll{context.Request.RouteValues["Controller"]}");
            _logger.LogInformation($"Action Name:{context.Request.RouteValues["Action"]}");
            _logger.LogInformation($"Request Method:{context.Request.Method}");
            _logger.LogInformation($"Request Path:{context.Request.Path}");
            await _next(context);
            _logger.LogInformation($"Response Statuscode:{context.Response.StatusCode}");
            _logger.LogInformation($"Response Time:{DateTime.Now}");
        }
    }
}
