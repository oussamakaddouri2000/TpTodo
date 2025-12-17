using Microsoft.AspNetCore.Mvc.Filters;
using System.IO;

public class LogFilter : IActionFilter
{
    public void OnActionExecuting(ActionExecutingContext context) { }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        string logPath = "logs.txt";
        string logLine = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - " +
                        $"{context.HttpContext.User?.Identity?.Name ?? "Admin"} - " +
                        $"{context.Controller?.GetType().Name.Replace("Controller", "")} - " +
                        $"{context.ActionDescriptor.DisplayName}";

        File.AppendAllText(logPath, logLine + Environment.NewLine);
    }
}