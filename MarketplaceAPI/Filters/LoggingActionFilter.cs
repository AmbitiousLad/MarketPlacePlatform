using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace MarketplaceAPI.Filters
{
    /// <summary>
    /// Action filter that logs request and response information
    /// </summary>
    public class LoggingActionFilter : IActionFilter
    {
        private readonly ILogger<LoggingActionFilter> _logger;

        public LoggingActionFilter(ILogger<LoggingActionFilter> logger)
        {
            _logger = logger;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            var actionName = context.ActionDescriptor.DisplayName;
            var requestMethod = context.HttpContext.Request.Method;
            var requestPath = context.HttpContext.Request.Path;

            _logger.LogInformation(
                "Executing action: {ActionName} | Method: {Method} | Path: {Path}",
                actionName, requestMethod, requestPath);

            // Store start time in HttpContext items for calculating duration
            context.HttpContext.Items["ActionStartTime"] = Stopwatch.GetTimestamp();
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            var actionName = context.ActionDescriptor.DisplayName;

            // Calculate execution time
            if (context.HttpContext.Items["ActionStartTime"] is long startTime)
            {
                var elapsedMilliseconds = (Stopwatch.GetTimestamp() - startTime) * 1000.0 / Stopwatch.Frequency;

                _logger.LogInformation(
                    "Executed action: {ActionName} | Duration: {Duration}ms | Status: {StatusCode}",
                    actionName, elapsedMilliseconds, context.HttpContext.Response.StatusCode);
            }

            // Log exceptions if any
            if (context.Exception != null)
            {
                _logger.LogError(
                    context.Exception,
                    "Action {ActionName} threw an exception",
                    actionName);
            }
        }
    }
}