// ============================================================
// Models/User.cs  –  Week 4 Question 1
// ============================================================
//
// User represents a record in our (in-memory) user store.
//
// In a real application this would be an EF Core entity mapped
// to a database table, with the password stored as a bcrypt hash.
//
// Properties:
//   Id       – surrogate primary key
//   Username – unique login name
//   Password – plain-text for demo only (hash in production!)
//   Role     – used to populate ClaimTypes.Role in the JWT so
//              that [Authorize(Roles = "...")] works correctly.
// ============================================================

namespace JwtAuthDemo.Models
{
    /// <summary>
    /// Represents a registered user in the system.
    /// </summary>
    public class User
    {
        /// <summary>Unique user identifier.</summary>
        public int Id { get; set; }

        /// <summary>User's login name.</summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// User's password.
        /// WARNING: Plain-text is used here for demonstration only.
        ///          In production use BCrypt / PBKDF2 hashing.
        /// </summary>
        public string Password { get; set; } = string.Empty;

        /// <summary>
        /// User's role (e.g. "Admin", "User").
        /// Embedded as ClaimTypes.Role inside the JWT so that
        /// [Authorize(Roles = "Admin")] works on secured endpoints.
        /// </summary>
        public string Role { get; set; } = string.Empty;
    }
}
