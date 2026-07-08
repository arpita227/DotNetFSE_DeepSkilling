// ============================================================
// Program.cs  –  Exercise 4  (Week 3)
// ============================================================
// Configures the ASP.NET Core 8 Web API pipeline with Swagger
// for testing the CRUD action methods (POST, GET, PUT, DELETE).
// ============================================================

using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ── Register Controllers ──────────────────────────────────────
builder.Services.AddControllers();

// ── Swagger / OpenAPI ─────────────────────────────────────────
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "Employee CRUD API – Exercise 4 (Week 3)",
        Version     = "v1",
        Description = "Demonstrates Web API CRUD operations: " +
                      "POST (Create), GET (Read), PUT (Update), DELETE (Delete). " +
                      "Focus: PUT action using [FromBody] with validation."
    });

    // Include XML doc comments (/// <summary> tags) in Swagger UI
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

// ── Swagger UI available at http://localhost:5004 ─────────────
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Employee CRUD API v1");
    c.RoutePrefix = string.Empty;   // Swagger UI served at root "/"
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
