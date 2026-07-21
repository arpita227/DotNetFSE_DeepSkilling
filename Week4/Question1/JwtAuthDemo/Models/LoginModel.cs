// ============================================================
// Models/LoginModel.cs  –  Week 4 Question 1
// ============================================================
//
// LoginModel is the request body that the client sends to
// POST /api/Auth/login to authenticate.
//
// Fields:
//   Username – the user's login name
//   Password – the user's password (plain text for demo;
//              use hashing in production!)
//
// [FromBody] in the controller deserialises the JSON body
// into this model automatically.
// ============================================================

namespace JwtAuthDemo.Models
{
    /// <summary>
    /// Request body for the POST /api/Auth/login endpoint.
    /// </summary>
    public class LoginModel
    {
        /// <summary>The user's login name.</summary>
        public string Username { get; set; } = string.Empty;

        /// <summary>
        /// The user's password.
        /// NOTE: In production, store and compare password hashes
        ///       (e.g., BCrypt / PBKDF2), never plain-text.
        /// </summary>
        public string Password { get; set; } = string.Empty;
    }
}
