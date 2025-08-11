using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;

namespace DotNetPractical.API.Filters
{
    public class CustomExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<CustomExceptionFilter> _logger;

        public CustomExceptionFilter(ILogger<CustomExceptionFilter> logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {            
            // Map known exceptions to specific HTTP codes
            if (context.Exception is KeyNotFoundException)
            {
                context.Result = new NotFoundObjectResult(new
                {
                    statusCode = StatusCodes.Status404NotFound,
                    message = context.Exception.Message
                });
                context.ExceptionHandled = true;
            }
            else if (context.Exception is ArgumentException)
            {
                context.Result = new BadRequestObjectResult(new
                {
                    statusCode = StatusCodes.Status400BadRequest,
                    message = context.Exception.Message
                });
                context.ExceptionHandled = true;
            }
            // else → let middleware handle it
        }
    }

}
