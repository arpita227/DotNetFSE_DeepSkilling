// ============================================================
// Program.cs  –  Application Entry Point (.NET 8 Web API)
// ============================================================
// In .NET 6+ the Startup class was merged into Program.cs using
// the "minimal hosting model". This single file replaces both
// Startup.cs AND the old Main(string[] args) entry point.
//
// Equivalent legacy files (ASP.NET 4.5 / Web API 2):
//   • WebApiConfig.cs  – route & formatter registration
//   • RouteConfig.cs   – MVC route registration
//   • Startup.cs       – OWIN middleware pipeline
// ============================================================

// ----- 1. Create the WebApplication builder -----
// The builder gives us access to:
//   builder.Services  → Dependency Injection (DI) container
//   builder.Configuration → appsettings.json, environment vars …
//   builder.Environment   → IWebHostEnvironment (Dev / Prod …)
var builder = WebApplication.CreateBuilder(args);

// ----- 2. Register Services (Dependency Injection) -----
// This is equivalent to ConfigureServices() in the old Startup.cs.

// AddControllers() registers MVC controller support.
// It enables [ApiController], [Route], [HttpGet] … attributes.
builder.Services.AddControllers();

// AddEndpointsApiExplorer() is required by Swagger to discover
// all minimal-API and controller endpoints automatically.
builder.Services.AddEndpointsApiExplorer();

// AddSwaggerGen() registers the Swagger (OpenAPI) document generator.
// This produces the JSON spec consumed by the Swagger UI.
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title   = "First Web API – Exercise 1",
        Version = "v1",
        Description =
            "A simple ASP.NET Core Web API demonstrating " +
            "GET, POST, PUT and DELETE (CRUD) action verbs."
    });
});

// ----- 3. Build the WebApplication -----
var app = builder.Build();

// ----- 4. Configure the HTTP Request Pipeline (Middleware) -----
// Middleware is executed in the ORDER it is registered here.
// Each piece of middleware can short-circuit the pipeline (e.g., auth).

// Enable Swagger UI only in the Development environment.
// In Production you would protect / disable this endpoint.
if (app.Environment.IsDevelopment())
{
    // Serves the Swagger JSON document at /swagger/v1/swagger.json
    app.UseSwagger();

    // Serves the interactive Swagger UI at /swagger
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "First Web API v1");
        c.RoutePrefix = string.Empty; // Make Swagger the root page
    });
}

// Redirect all HTTP requests to HTTPS
app.UseHttpsRedirection();

// Enable Authorization middleware (checks [Authorize] attributes)
app.UseAuthorization();

// Map all controller routes to their action methods.
// This reads [Route] and [HttpGet/Post/Put/Delete] attributes.
app.MapControllers();

// ----- 5. Start the Web Server -----
app.Run();
