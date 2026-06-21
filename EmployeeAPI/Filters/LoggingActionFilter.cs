using Microsoft.AspNetCore.Mvc.Filters;

namespace EmployeeAPI.Filters
{
    public class LoggingActionFilter:ActionFilterAttribute
    {
        /* using filters
         * public override void OnActionExecuting(ActionExecutingContext context)
         {
             var Actionname = context.ActionDescriptor.DisplayName;
             Console.WriteLine($"Action name:{Actionname}");

             Console.WriteLine($"Request Time:{DateTime.Now}");

             foreach(var val in context.ActionArguments)
             {
                 Console.WriteLine($"Parmeters:{val.Key}={val.Value}");
             }
             Console.WriteLine("Before action method");
         }

         //after action execution

         public override void OnActionExecuted(ActionExecutedContext context)
         {
             Console.WriteLine($"Response time:{DateTime.Now}");
             Console.WriteLine($"Response code:{context.HttpContext.Response.StatusCode}");
             Console.WriteLine("After action method");

         }*/
        //---below using ilogger serilog--mainly used in real time project

        private readonly ILogger<LoggingActionFilter> _logger;
        public LoggingActionFilter(ILogger<LoggingActionFilter> logger)
        {
            _logger = logger;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var Actionname = context.ActionDescriptor.DisplayName;
           _logger.LogInformation($"Action name:{Actionname}");

            _logger.LogInformation($"Request Time:{DateTime.Now}");

            foreach (var val in context.ActionArguments)
            {
                _logger.LogInformation($"Parmeters:{val.Key}={val.Value}");
            }
            _logger.LogInformation("Before action method");
        }

        public override void OnActionExecuted(ActionExecutedContext context)
        {
            _logger.LogInformation($"Response time:{DateTime.Now}");
           _logger.LogInformation($"Response code:{context.HttpContext.Response.StatusCode}");
            _logger.LogInformation("After action method");
        }
    }
}
