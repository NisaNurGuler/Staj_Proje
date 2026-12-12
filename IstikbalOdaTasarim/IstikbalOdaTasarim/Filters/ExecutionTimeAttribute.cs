using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace IstikbalOdaTasarimAsistani.Filters
{
    public class ExecutionTimeAttribute : ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context,ActionExecutionDelegate next)
        {
            var timer = Stopwatch.StartNew();
            var resultContext = await next();
            timer.Stop();
            context.HttpContext.Response.Headers["X-Execution-Time-ms"] = timer.ElapsedMilliseconds.ToString();
        }
    }
}
