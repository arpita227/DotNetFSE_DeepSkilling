// ============================================================
// CustomAuthFilter.cs  –  Custom Authorization Action Filter
// ============================================================
//
// HOW ACTION FILTERS WORK:
//   The ASP.NET Core filter pipeline runs AROUND every controller
//   action in this order:
//
//   → OnActionExecuting   (before the action method runs)
//       – Inspect / modify the request, short-circuit if invalid
//   → [Action Method]     (your controller code)
//   → OnActionExecuted    (after the action method returns)
//       – Inspect / modify the response
//
// INHERITANCE:
//   ActionFilterAttribute  (abstract base in Microsoft.AspNetCore.Mvc.Filters)
//   already implements IActionFilter and IAsyncActionFilter.
//   We only need to override the methods we care about.
//
// USAGE:
//   [CustomAuthFilter]          ← on the whole controller  OR
//   [CustomAuthFilter]          ← on a single action method
// ============================================================

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace FiltersDemo.Filters
{
    /// <summary>
    /// Intercepts every request to the decorated controller / action
    /// and validates the Authorization header before the action runs.
    /// </summary>
    public class CustomAuthFilter : ActionFilterAttribute
    {
        // ── OnActionExecuting ─────────────────────────────────────────
        // Called BEFORE the controller action method executes.
        // Setting context.Result here short-circuits the pipeline:
        // the action method is NEVER called, and the result is returned
        // directly to the client.
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // Step 1: Check if 'Authorization' key exists in the request header
            bool hasAuthHeader = context.HttpContext.Request.Headers
                                        .ContainsKey("Authorization");

            if (!hasAuthHeader)
            {
                // Short-circuit: return 400 Bad Request immediately
                context.Result = new BadRequestObjectResult(
                    "Invalid request - No Auth token");
                return;
            }

            // Step 2: Header exists – check that its value contains 'Bearer'
            string authHeaderValue = context.HttpContext.Request.Headers["Authorization"]
                                            .ToString();

            if (!authHeaderValue.Contains("Bearer", StringComparison.OrdinalIgnoreCase))
            {
                // Short-circuit: token present but Bearer keyword missing
                context.Result = new BadRequestObjectResult(
                    "Invalid request - Token present but Bearer unavailable");
                return;
            }

            // Step 3: All checks passed – allow the request to proceed
            base.OnActionExecuting(context);
        }

        // ── OnActionExecuted ──────────────────────────────────────────
        // Called AFTER the action method returns (or is short-circuited).
        // Not overridden here – default implementation is used.
    }
}
