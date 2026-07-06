// ============================================================
// CustomExceptionFilter.cs  –  Global Exception Filter
// ============================================================
//
// HOW EXCEPTION FILTERS WORK:
//   Implements IExceptionFilter (Microsoft.AspNetCore.Mvc.Filters).
//   The OnException method is called whenever an unhandled exception
//   escapes a controller action.
//
// WebApiCompatShim note:
//   In Web API 2 (.NET 4.5) the equivalent was:
//       context.Result = new ExceptionResult(ex, this);
//   That required the NuGet package:
//       Microsoft.AspNetCore.Mvc.WebApiCompatShim
//   In .NET 8 this package is obsolete. The native equivalent is:
//       context.Result = new ObjectResult(...) { StatusCode = 500 }
//   which achieves the exact same effect without any extra package.
//
// FILE LOGGING:
//   Exceptions are written to  Logs/exceptions.log  next to the exe.
//   In production you would use ILogger<T> or a library like Serilog.
// ============================================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FiltersDemo.Filters
{
    /// <summary>
    /// Catches any unhandled exception from a controller action,
    /// writes the details to a log file, and returns a 500 response.
    /// </summary>
    public class CustomExceptionFilter : IExceptionFilter
    {
        // Path to the log file (relative to the application base directory)
        private static readonly string LogDirectory =
            Path.Combine(AppContext.BaseDirectory, "Logs");

        private static readonly string LogFilePath =
            Path.Combine(LogDirectory, "exceptions.log");

        // ── OnException ───────────────────────────────────────────────
        // Called automatically by the MVC filter pipeline when an
        // unhandled exception occurs in any registered controller action.
        public void OnException(ExceptionContext context)
        {
            // ── 1. Fetch exception details from the context ───────────
            Exception ex = context.Exception;

            string errorMessage = $"""
                [{DateTime.Now:yyyy-MM-dd HH:mm:ss}]
                Type       : {ex.GetType().FullName}
                Message    : {ex.Message}
                StackTrace : {ex.StackTrace}
                ----------------------------------------
                """;

            // ── 2. Write exception to a log file ─────────────────────
            try
            {
                // Create the Logs directory if it does not exist
                Directory.CreateDirectory(LogDirectory);
                File.AppendAllText(LogFilePath, errorMessage + Environment.NewLine);
            }
            catch
            {
                // If file writing fails, swallow the secondary error
                // so we still return a response to the client
            }

            // ── 3. Set the Result on the exception context ────────────
            // Setting context.Result marks the exception as "handled":
            // the framework will NOT rethrow it or call any further
            // exception handlers.
            //
            // Web API 2 equivalent (requires WebApiCompatShim):
            //   context.Result = new ExceptionResult(ex, this);
            //
            // .NET 8 native equivalent:
            context.Result = new ObjectResult(new
            {
                StatusCode = 500,
                Error      = "Internal Server Error",
                Message    = ex.Message,
                LogFile    = LogFilePath
            })
            {
                StatusCode = StatusCodes.Status500InternalServerError
            };

            // Mark the exception as handled so it does not propagate
            context.ExceptionHandled = true;
        }
    }
}
