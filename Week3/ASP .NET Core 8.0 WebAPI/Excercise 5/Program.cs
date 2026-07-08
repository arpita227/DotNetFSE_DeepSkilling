// ============================================================
// Program.cs  –  Exercise 5  (Week 3)
// ============================================================
//
// This file replaces the old Startup.cs pattern.
// In ASP.NET Core 6+ the ConfigureServices() and Configure()
// methods are merged into a single Program.cs file.
//
// OLD Startup.cs pattern       → NEW Program.cs equivalent
// ─────────────────────────────────────────────────────────
// ConfigureServices(services)  → builder.Services.*
// Configure(app, env)          → app.*
//
// ============================================================
// WHAT IS CORS?
// ─────────────
// Cross-Origin Resource Sharing (CORS) is a browser security
// policy that blocks web pages from making requests to a
// different origin (protocol + domain + port) than the one
// that served the page.
//
// Example: A React app on http://localhost:3000 calling this
// API on http://localhost:5005 is a cross-origin request.
// Without CORS configuration the browser will block it.
//
// ENABLING CORS IN ASP.NET CORE:
//  1. Define a named policy with builder.Services.AddCors(...)
//  2. Apply it in the middleware pipeline with app.UseCors(...)
//
// No extra NuGet package needed – CORS support is built into
// Microsoft.AspNetCore.Cors (part of the framework).
//
// ============================================================

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ── ① CORS ───────────────────────────────────────────────────
// Define a named CORS policy that allows any local front-end
// application to call this Web API.
//
// In production, replace AllowAnyOrigin() with
// WithOrigins("https://your-frontend.com") for security.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocalApps", policy =>
    {
        policy
            .AllowAnyOrigin()   // Allow requests from any origin (local apps)
            .AllowAnyHeader()   // Allow any HTTP header (e.g. Authorization)
            .AllowAnyMethod();  // Allow GET, POST, PUT, DELETE, etc.
    });
});

// ── ② JWT Authentication ─────────────────────────────────────
// Equivalent of ConfigureServices() in old Startup.cs.
//
// The SAME secret key, issuer and audience MUST be used here
// and in AuthController.GenerateJSONWebToken() – they form the
// validation pair:  generator  ↔  validator.
string securityKey = "mysuperdupersecret";
var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(securityKey));

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultSignInScheme       = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, x =>
{
    x.TokenValidationParameters = new TokenValidationParameters
    {
        // ── What to validate ──────────────────────────────────
        ValidateIssuer           = true,   // Check token.issuer == ValidIssuer
        ValidateAudience         = true,   // Check token.audience == ValidAudience
        ValidateLifetime         = true,   // Reject expired tokens (Task 3)
        ValidateIssuerSigningKey = true,   // Verify HMAC-SHA256 signature

        // ── Setup validate data ───────────────────────────────
        // These MUST match the values used in GenerateJSONWebToken()
        ValidIssuer      = "mySystem",
        ValidAudience    = "myUsers",
        IssuerSigningKey = symmetricSecurityKey
    };
});

// ── ③ Controllers ─────────────────────────────────────────────
builder.Services.AddControllers();

// ── ④ Swagger with Bearer Token Support ──────────────────────
// Allows you to test JWT-protected endpoints directly in
// Swagger UI by clicking the Authorize button and pasting a token.
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "JWT Authentication Demo – Exercise 5 (Week 3)",
        Version     = "v1",
        Description = "Demonstrates CORS enablement, JWT Bearer authentication, " +
                      "Claims, role-based [Authorize], and token expiration."
    });

    // Tell Swagger UI to send "Authorization: Bearer <token>" header
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name        = "Authorization",
        Type        = SecuritySchemeType.Http,
        Scheme      = "bearer",
        BearerFormat = "JWT",
        In          = ParameterLocation.Header,
        Description = "Step 1: Call GET /api/Auth to get a token.\n" +
                      "Step 2: Click 'Authorize' and paste: Bearer <token>"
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

    // Include XML doc comments (/// <summary> tags) in Swagger UI
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

// ── ⑤ Middleware Pipeline ─────────────────────────────────────
// ORDER MATTERS in ASP.NET Core middleware:
//   UseCors must come before UseAuthentication/UseAuthorization
//   UseAuthentication must come before UseAuthorization

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "JWT Demo v1");
    c.RoutePrefix = string.Empty;   // Swagger UI at root "/"
});

// Apply the named CORS policy defined above to all requests
app.UseCors("AllowLocalApps");

app.UseHttpsRedirection();

// ── app.UseAuthentication() ───────────────────────────────────
// Equivalent of Configure() in old Startup.cs.
// MUST be called before UseAuthorization().
// This enables the JWT middleware to read and validate the
// Authorization: Bearer <token> header on every incoming request.
app.UseAuthentication();

app.UseAuthorization();
app.MapControllers();
app.Run();
