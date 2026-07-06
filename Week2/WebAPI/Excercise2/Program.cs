// ============================================================
// Program.cs  –  Entry Point with Swagger / OpenAPI configured
// ============================================================
// In .NET 8 the minimal hosting model merges the old Startup.cs,
// WebApiConfig.cs and Global.asax into this single file.
//
// Legacy ASP.NET 4.5 equivalent calls are shown in comments:
//   ConfigureServices()  →  builder.Services.Xxx()
//   Configure()          →  app.UseXxx()
// ============================================================

using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ── ConfigureServices (DI Container) ──────────────────────────
builder.Services.AddControllers();

// ── AddSwaggerGen ──────────────────────────────────────────────
// Registers the Swagger document generator.
// Equivalent to the snippet in the exercise:
//
//   services.AddSwaggerGen(c => {
//       c.SwaggerDoc("v1", new Info { Title = "Swagger Demo", ... });
//   });
//
// Note: In .NET 8 / Swashbuckle 6.x, "Info" is "OpenApiInfo" and
// "Contact" / "License" are "OpenApiContact" / "OpenApiLicense".
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "Swagger Demo",
        Version     = "v1",
        Description = "TBD",
        TermsOfService = new Uri("https://www.example.com"),
        Contact = new OpenApiContact
        {
            Name  = "John Doe",
            Email = "john@xyzmail.com",
            Url   = new Uri("https://www.example.com")
        },
        License = new OpenApiLicense
        {
            Name = "License Terms",
            Url  = new Uri("https://www.example.com")
        }
    });

    // Include XML doc comments (<summary> tags) in the Swagger UI
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = System.IO.Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (System.IO.File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);
});

// ── Build ──────────────────────────────────────────────────────
var app = builder.Build();

// ── Configure (Middleware Pipeline) ───────────────────────────
// In .NET 4.5 this would be inside Startup.Configure() or Global.asax.

// UseSwagger() → serves the OpenAPI JSON at /swagger/v1/swagger.json
app.UseSwagger();

// UseSwaggerUI() → serves the interactive HTML UI at /swagger
app.UseSwaggerUI(c =>
{
    // Specifying the Swagger JSON endpoint
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Swagger Demo");

    // Make Swagger UI load at the root URL "/"
    c.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
