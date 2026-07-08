// ============================================================
// AuthController.cs  –  Exercise 5  (Week 3)
// ============================================================
//
// CONCEPTS DEMONSTRATED:
//
//  ① [AllowAnonymous]  – applied to the whole controller so the
//                        token-generation endpoint is publicly
//                        accessible without a prior token.
//
//  ② GenerateJSONWebToken (private helper)
//     • Creates a SymmetricSecurityKey from the shared secret
//     • Builds Claims (Role + UserId)
//     • Constructs JwtSecurityToken with issuer, audience,
//       claims, expiry and signing credentials
//     • Returns the serialised token string via WriteToken()
//
//  ③ Claims  – key-value pairs embedded inside the JWT payload:
//       ClaimTypes.Role  → used by [Authorize(Roles="...")] 
//       "UserId"         → custom claim (user-defined key)
//
//  ④ expires  – set to DateTime.Now.AddMinutes(2) for Task 3.
//     After 2 minutes the token is rejected and the API returns
//     401 Unauthorized (ValidateLifetime = true in Program.cs).
//
// NOTE: In a real app, userId and role come from a verified
//       credential check (database / identity store).
//       Here they are hardcoded for demonstration purposes.
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JwtDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    // ── [AllowAnonymous] ─────────────────────────────────────────
    // Skips the global [Authorize] check for this entire controller.
    // Anyone can call GET /api/Auth to obtain a token – even without
    // a prior valid token in the Authorization header.
    [AllowAnonymous]
    public class AuthController : ControllerBase
    {
        // =============================================================
        // GET  /api/Auth
        // Generates and returns a JWT for userId = 101, role = "Admin".
        //
        // The role "Admin" is embedded in the token's Claims.
        // The Employee controller's [Authorize(Roles = "POC,Admin")]
        // will allow this token through because "Admin" is present.
        // =============================================================

        /// <summary>
        /// Generates a JWT token for a hardcoded user (id=101, role=Admin).
        /// Use this token in the Authorization header for Employee endpoints.
        /// </summary>
        /// <remarks>
        /// Copy the returned string and set:
        /// <code>Authorization: Bearer &lt;token&gt;</code>
        /// in Postman or Swagger UI.
        /// </remarks>
        [HttpGet]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        public IActionResult GenerateToken()
        {
            // Hardcoded userId and role as per the exercise specification.
            // In production these would come from a validated login payload.
            int    userId   = 101;
            string userRole = "Admin";

            string token = GenerateJSONWebToken(userId, userRole);
            return Ok(token);
        }

        // =============================================================
        // PRIVATE HELPER  –  GenerateJSONWebToken
        //
        // Exactly matches the code given in the exercise specification.
        //
        // Parameters must align with what is configured in Program.cs:
        //   issuer    = "mySystem"    (ValidIssuer)
        //   audience  = "myUsers"     (ValidAudience)
        //   key       = "mysuperdupersecret"  (IssuerSigningKey)
        //
        // ⚠️  Task 3: expires is set to AddMinutes(2).
        //     After 2 minutes the token becomes invalid and the API
        //     returns 401 Unauthorized.  Change back to AddMinutes(10)
        //     for normal operation.
        // =============================================================
        private string GenerateJSONWebToken(int userId, string userRole)
        {
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("mysuperdupersecret"));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // ── Claims embedded inside the JWT payload ────────────────
            // ClaimTypes.Role  → read by [Authorize(Roles = "...")]
            // "UserId"         → custom claim, readable via HttpContext.User
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Role, userRole),
                new Claim("UserId", userId.ToString())
            };

            // ── Build the signed JWT ──────────────────────────────────
            // expires: Task 3 sets this to AddMinutes(2) so you can
            //          observe 401 Unauthorized after the token expires.
            var token = new JwtSecurityToken(
                        issuer:             "mySystem",
                        audience:           "myUsers",
                        claims:             claims,
                        expires:            DateTime.Now.AddMinutes(2),   // Task 3: 2-min expiry
                        signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
