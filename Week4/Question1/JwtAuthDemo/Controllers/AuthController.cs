// ============================================================
// Controllers/AuthController.cs  –  Week 4 Question 1
// ============================================================
//
// CONCEPTS DEMONSTRATED:
//
//  ① [AllowAnonymous]  – The login endpoint must be publicly
//                        accessible (no token required to get a
//                        token). Applied to the Login action.
//
//  ② LoginModel        – [FromBody] deserialises the JSON body
//                        into a LoginModel (Username + Password).
//
//  ③ IsValidUser()     – Simulates a credential check against
//                        an in-memory user store.  In production
//                        this would query a database and verify
//                        a password hash.
//
//  ④ GenerateJwtToken() – Private helper that:
//       • Reads Jwt:Key, Jwt:Issuer, Jwt:Audience,
//         Jwt:DurationInMinutes from appsettings.json via
//         IConfiguration (injected through constructor DI).
//       • Creates a SymmetricSecurityKey and SigningCredentials.
//       • Adds Claims (Name + Role) to the token payload.
//       • Builds a JwtSecurityToken with issuer, audience,
//         claims, expiry and signing credentials.
//       • Returns the serialised token string.
//
//  ⑤ Claims  – key-value pairs embedded in the JWT payload:
//       ClaimTypes.Name  → user's login name
//       ClaimTypes.Role  → user's role ("Admin" / "User")
//       "UserId"         → custom claim
//
//  ⑥ [Authorize]  – applied to SecuredEndpoint() to show that
//                   the endpoint requires a valid Bearer token.
//                   Returns 401 if no / invalid token is sent.
//
//  ⑦ Dependency Injection – IConfiguration is injected via the
//                           constructor so that JWT settings are
//                           read from appsettings.json at runtime.
// ============================================================

using JwtAuthDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JwtAuthDemo.Controllers
{
    /// <summary>
    /// Handles authentication: login (public) and a secured sample endpoint.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        // ── Dependency Injection ─────────────────────────────────────
        // IConfiguration gives access to appsettings.json values such
        // as Jwt:Key, Jwt:Issuer, Jwt:Audience, Jwt:DurationInMinutes.
        private readonly IConfiguration _configuration;

        /// <summary>
        /// Constructor – IConfiguration is injected by the DI container.
        /// </summary>
        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // =============================================================
        // ── In-Memory User Store ──────────────────────────────────────
        // Simulates a database of registered users.
        // In a real app: use Entity Framework Core + ASP.NET Core Identity
        //                and store BCrypt/PBKDF2 password hashes.
        // =============================================================
        private static readonly List<User> _users = new()
        {
            new User { Id = 1, Username = "admin",   Password = "admin123",  Role = "Admin" },
            new User { Id = 2, Username = "john",    Password = "john456",   Role = "User"  },
            new User { Id = 3, Username = "manager", Password = "mgr789",    Role = "Manager" }
        };

        // =============================================================
        // POST  /api/Auth/login
        // ─────────────────────────────────────────────────────────────
        // PUBLIC endpoint – no [Authorize] or [AllowAnonymous] attribute
        // needed here because the global default does NOT require auth.
        // [AllowAnonymous] is added explicitly for clarity.
        //
        // Request body (JSON):
        //   { "username": "admin", "password": "admin123" }
        //
        // Response (200 OK):
        //   { "token": "<jwt_string>" }
        //
        // Response (401 Unauthorized) if credentials are wrong.
        // =============================================================

        /// <summary>
        /// Authenticates a user and returns a JWT Bearer token on success.
        /// </summary>
        /// <remarks>
        /// Sample request body:
        /// <code>
        /// { "username": "admin", "password": "admin123" }
        /// </code>
        /// Copy the returned token value and click **Authorize** above,
        /// then enter: <c>Bearer &lt;token&gt;</c>
        /// </remarks>
        [HttpPost("login")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult Login([FromBody] LoginModel model)
        {
            // ── Step 1: Validate credentials ─────────────────────────
            // IsValidUser checks Username + Password against the in-memory
            // store.  Returns the matched User or null.
            var user = IsValidUser(model);

            if (user == null)
            {
                // Invalid credentials → 401 Unauthorized
                return Unauthorized(new { Message = "Invalid username or password." });
            }

            // ── Step 2: Generate JWT token ───────────────────────────
            // GenerateJwtToken reads settings from appsettings.json and
            // embeds the user's name and role as Claims in the token.
            var token = GenerateJwtToken(user);

            // ── Step 3: Return token ─────────────────────────────────
            // The client stores this token and sends it in subsequent
            // requests as:  Authorization: Bearer <token>
            return Ok(new { Token = token });
        }

        // =============================================================
        // GET  /api/Auth/secured
        // ─────────────────────────────────────────────────────────────
        // SECURED endpoint – requires a valid Bearer token.
        // The [Authorize] attribute tells ASP.NET Core to run the JWT
        // middleware before reaching this action.
        //   • No / invalid token   → 401 Unauthorized
        //   • Valid token          → 200 OK with user info
        // =============================================================

        /// <summary>
        /// A secured endpoint that requires a valid JWT Bearer token.
        /// Returns information extracted from the token's Claims.
        /// </summary>
        [HttpGet("secured")]
        [Authorize]                     // ← Requires valid Bearer token
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult SecuredEndpoint()
        {
            // HttpContext.User is populated by the JWT middleware after
            // validating the Bearer token.  We read the Claims from it.
            var username = User.Identity?.Name;
            var role     = User.Claims
                               .FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            var userId   = User.Claims
                               .FirstOrDefault(c => c.Type == "UserId")?.Value;

            return Ok(new
            {
                Message  = "You have successfully accessed a secured endpoint!",
                Username = username,
                Role     = role,
                UserId   = userId
            });
        }

        // =============================================================
        // GET  /api/Auth/admin-only
        // ─────────────────────────────────────────────────────────────
        // ROLE-RESTRICTED endpoint.  Only tokens whose ClaimTypes.Role
        // equals "Admin" are allowed in.
        //   • Token with Role = "User"   → 403 Forbidden
        //   • Token with Role = "Admin"  → 200 OK
        // =============================================================

        /// <summary>
        /// Admin-only secured endpoint.
        /// Returns 403 Forbidden if the token's role is not "Admin".
        /// </summary>
        [HttpGet("admin-only")]
        [Authorize(Roles = "Admin")]    // ← Only "Admin" role allowed
        [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public IActionResult AdminOnly()
        {
            return Ok(new
            {
                Message = "Welcome, Admin! You can access this restricted endpoint.",
                Username = User.Identity?.Name
            });
        }

        // =============================================================
        // PRIVATE HELPERS
        // =============================================================

        /// <summary>
        /// Validates credentials against the in-memory user store.
        /// Returns the matched User, or null if credentials are wrong.
        /// </summary>
        private User? IsValidUser(LoginModel model)
        {
            // Case-insensitive username match + case-sensitive password match.
            // In production: query the DB and verify a BCrypt/PBKDF2 hash.
            return _users.FirstOrDefault(u =>
                string.Equals(u.Username, model.Username,
                              StringComparison.OrdinalIgnoreCase) &&
                u.Password == model.Password);
        }

        /// <summary>
        /// Creates and signs a JWT token for the given user.
        /// Settings are read from the "Jwt" section of appsettings.json.
        /// </summary>
        private string GenerateJwtToken(User user)
        {
            // ── ① Read settings from appsettings.json ────────────────
            // IConfiguration["Jwt:Key"] reads the nested JSON path.
            var jwtKey      = _configuration["Jwt:Key"]!;
            var jwtIssuer   = _configuration["Jwt:Issuer"]!;
            var jwtAudience = _configuration["Jwt:Audience"]!;
            int duration    = int.Parse(_configuration["Jwt:DurationInMinutes"] ?? "60");

            // ── ② Build the symmetric signing key ────────────────────
            // SymmetricSecurityKey wraps the UTF-8 bytes of the secret.
            // The SAME key must be used here and in Program.cs for
            // validation to succeed.
            var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // ── ③ Define Claims ───────────────────────────────────────
            // Claims are name-value pairs embedded in the JWT payload.
            // They are read back from HttpContext.User after validation.
            //
            //  ClaimTypes.Name  → User.Identity.Name in controller actions
            //  ClaimTypes.Role  → enables [Authorize(Roles = "Admin")]
            //  "UserId"         → custom claim (user-defined key name)
            var claims = new[]
            {
                new Claim(ClaimTypes.Name,  user.Username),
                new Claim(ClaimTypes.Role,  user.Role),
                new Claim("UserId",         user.Id.ToString()),
                // JwtRegisteredClaimNames.Sub is the standard "subject" claim
                new Claim(JwtRegisteredClaimNames.Sub,   user.Username),
                // Jti (JWT ID) is a unique identifier for this specific token
                new Claim(JwtRegisteredClaimNames.Jti,   Guid.NewGuid().ToString())
            };

            // ── ④ Build the JwtSecurityToken ──────────────────────────
            // This is the structured JWT (header + payload + signature).
            //   issuer             → "iss" claim  (must match ValidIssuer)
            //   audience           → "aud" claim  (must match ValidAudience)
            //   claims             → payload claims
            //   expires            → "exp" claim  (ValidateLifetime checks this)
            //   signingCredentials → signature (ValidateIssuerSigningKey checks this)
            var token = new JwtSecurityToken(
                issuer:             jwtIssuer,
                audience:           jwtAudience,
                claims:             claims,
                expires:            DateTime.Now.AddMinutes(duration),
                signingCredentials: creds
            );

            // ── ⑤ Serialise to a compact string ──────────────────────
            // Returns the Base64url-encoded "xxxxx.yyyyy.zzzzz" JWT string
            // that the client will send in the Authorization header.
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
