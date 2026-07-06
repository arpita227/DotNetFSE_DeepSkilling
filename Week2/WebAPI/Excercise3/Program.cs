// ============================================================
// Program.cs  –  Exercise 3
// ============================================================

using FiltersDemo.Filters;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ── Register Controllers + Global CustomExceptionFilter ───────
// Adding CustomExceptionFilter here registers it GLOBALLY –
// it will catch exceptions from ALL controllers, not just one.
// In the old Startup.cs pattern this was done with:
//   config.Filters.Add(new CustomExceptionFilter());
builder.Services.AddControllers(options =>
{
    options.Filters.Add<CustomExceptionFilter>();
});

// ── Swagger ───────────────────────────────────────────────────
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "Filters Demo – Exercise 3",
        Version     = "v1",
        Description = "Demonstrates custom Action Filter (Auth) and Exception Filter."
    });

    // Tell Swagger UI how to send an Authorization header so you can
    // test the CustomAuthFilter directly from the browser.
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name        = "Authorization",
        Type        = SecuritySchemeType.Http,
        Scheme      = "bearer",
        In          = ParameterLocation.Header,
        Description = "Enter: Bearer <your-token>"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id   = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    // Include XML doc comments in Swagger UI
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Filters Demo v1");
    c.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
