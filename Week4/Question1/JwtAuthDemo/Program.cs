// ============================================================
// Program.cs  –  Week 4 Question 1  (JWT Authentication Demo)
// ============================================================
//
// ASP.NET Core 8 merges the old Startup.cs pattern into a
// single Program.cs using the "minimal hosting model".
//
//   OLD Startup.cs pattern           → NEW Program.cs equivalent
//   ────────────────────────────────   ──────────────────────────
//   ConfigureServices(services) {...} → builder.Services.*
//   Configure(app, env)         {...} → app.*
//
// MIDDLEWARE ORDER RULES (must be respected):
//   1. app.UseSwagger / UseSwaggerUI   – before routing
//   2. app.UseHttpsRedirection
//   3. app.UseAuthentication           – BEFORE UseAuthorization
//   4. app.UseAuthorization
//   5. app.MapControllers
//
// ============================================================
//
// STEP-BY-STEP WALKTHROUGH:
//
//  ① builder.Services.AddAuthentication("Bearer")
//      Registers the authentication services and sets the
//      default scheme to "Bearer" (JwtBearerDefaults.AuthenticationScheme).
//
//  ② .AddJwtBearer(...)
//      Wires up the JWT middleware with TokenValidationParameters
//      that control what the middleware validates on every request.
//
//  ③ TokenValidationParameters
//      ValidateIssuer           = true  → check token.iss == ValidIssuer
//      ValidateAudience         = true  → check token.aud == ValidAudience
//      ValidateLifetime         = true  → reject expired tokens (exp claim)
//      ValidateIssuerSigningKey = true  → verify HMAC-SHA256 signature
//      ValidIssuer / ValidAudience      → must match appsettings.json values
//      IssuerSigningKey                 → must use the same key as used to
//                                         sign the token in AuthController
//
//  ④ builder.Services.AddAuthorization()
//      Registers the [Authorize] attribute processing pipeline.
//
//  ⑤ app.UseAuthentication()
//      Enables the JWT middleware.  It reads the "Authorization: Bearer
//      <token>" header and validates the token on every HTTP request.
//      MUST be called before app.UseAuthorization().
//
// ============================================================

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ── ① JWT Authentication ──────────────────────────────────────────
//
// builder.Configuration["Jwt:Key"] reads from the "Jwt" section of
// appsettings.json.  The SAME values MUST be used here (for
// validation) and in AuthController.GenerateJwtToken() (for signing).
//
// If Key, Issuer or Audience are missing the app will throw at startup.

builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            // ── What to validate ──────────────────────────────────────
            ValidateIssuer           = true,   // Check "iss" claim
            ValidateAudience         = true,   // Check "aud" claim
            ValidateLifetime         = true,   // Reject expired tokens
            ValidateIssuerSigningKey = true,   // Verify HMAC signature

            // ── Expected values ───────────────────────────────────────
            // These MUST match what AuthController embeds in the token.
            ValidIssuer      = builder.Configuration["Jwt:Issuer"],
            ValidAudience    = builder.Configuration["Jwt:Audience"],

            // ── Signing key ───────────────────────────────────────────
            // IssuerSigningKey = same SymmetricSecurityKey used in GenerateJwtToken().
            // The middleware uses this to verify the token's HMAC-SHA256 signature.
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

// ── ② Authorization ───────────────────────────────────────────────
// Registers the services needed to process [Authorize] attributes,
// including role-based checks like [Authorize(Roles = "Admin")].
builder.Services.AddAuthorization();

// ── ③ Controllers ─────────────────────────────────────────────────
builder.Services.AddControllers();

// ── ④ Swagger with JWT Bearer Token Support ───────────────────────
// Configures Swagger UI so you can test protected endpoints by
// clicking the Authorize button and pasting a Bearer token.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "JWT Authentication Demo – Week 4 Question 1",
        Version     = "v1",
        Description = "Demonstrates JWT-based authentication in ASP.NET Core 8.\n\n" +
                      "Steps to test:\n" +
                      "1. POST /api/Auth/login with valid credentials to get a token.\n" +
                      "2. Click **Authorize** and enter: Bearer <token>\n" +
                      "3. Call GET /api/Auth/secured to access the protected endpoint."
    });

    // Tell Swagger UI to include the "Authorization: Bearer <token>" header
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name         = "Authorization",
        Type         = SecuritySchemeType.Http,
        Scheme       = "bearer",
        BearerFormat = "JWT",
        In           = ParameterLocation.Header,
        Description  = "Enter your JWT token in the field below.\n" +
                       "Example: eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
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

// ── Build the app ─────────────────────────────────────────────────
var app = builder.Build();

// ── ⑤ Middleware Pipeline ─────────────────────────────────────────
// ⚠️  ORDER MATTERS in ASP.NET Core middleware!
//     UseAuthentication MUST come before UseAuthorization.

// Swagger UI – available at the app root "/"
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "JWT Auth Demo v1");
    c.RoutePrefix = string.Empty;   // Serve Swagger UI at "/"
});

app.UseHttpsRedirection();

// ── app.UseAuthentication() ───────────────────────────────────────
// Enables the JWT middleware to read and validate the
// "Authorization: Bearer <token>" header on every incoming request.
// Sets HttpContext.User (ClaimsPrincipal) so controllers can read claims.
// MUST be called BEFORE UseAuthorization().
app.UseAuthentication();

// ── app.UseAuthorization() ────────────────────────────────────────
// Checks [Authorize] / [Authorize(Roles="...")] attributes.
// Must come AFTER UseAuthentication() so the user identity is set.
app.UseAuthorization();

app.MapControllers();
app.Run();
