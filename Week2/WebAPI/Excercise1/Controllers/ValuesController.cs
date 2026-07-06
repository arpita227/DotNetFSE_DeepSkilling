// ============================================================
// ValuesController.cs  –  Sample API Controller (Exercise 1)
// ============================================================
// CONCEPTS DEMONSTRATED:
//
//  ① ApiController   – Base class that provides automatic:
//                       • Model validation (400 Bad Request)
//                       • Binding source inference ([FromBody] etc.)
//                       • Problem details responses
//
//  ② [Route]         – Attribute Routing: defines the URL pattern.
//                       "api/[controller]" → /api/Values
//
//  ③ Action Verbs    – HTTP methods mapped to controller methods:
//                       [HttpGet]    → Read   (SELECT)
//                       [HttpPost]   → Create (INSERT)
//                       [HttpPut]    → Update (UPDATE)
//                       [HttpDelete] → Delete (DELETE)
//
//  ④ IActionResult   – Return type that lets us return any
//                       HTTP status code with a body.
//                       Common helpers:
//                         Ok(data)                → 200 OK
//                         Created(uri, data)      → 201 Created
//                         NoContent()             → 204 No Content
//                         BadRequest(error)       → 400 Bad Request
//                         Unauthorized()          → 401 Unauthorized
//                         NotFound()              → 404 Not Found
//                         StatusCode(500, msg)    → 500 Internal Server Error
// ============================================================

using Microsoft.AspNetCore.Mvc;

namespace FirstWebApi.Controllers
{
    // ── [ApiController] ──────────────────────────────────────────
    // Marks this class as a Web API controller.
    // Inherits from ControllerBase (NOT Controller – we don't need Views).
    // [ApiController] enables automatic model validation + better defaults.
    [ApiController]

    // ── [Route("api/[controller]")] ──────────────────────────────
    // Attribute routing: [controller] is a token replaced at runtime
    // with the class name minus "Controller" → "Values"
    // Full URL: https://localhost:{port}/api/Values
    [Route("api/[controller]")]
    public class ValuesController : ControllerBase
    {
        // ── In-memory data store (simulates a database table) ─────
        // In a real application this would be injected via the
        // constructor using Dependency Injection (e.g., IValuesRepository).
        private static readonly List<string> _values = new()
        {
            "Apple",
            "Banana",
            "Cherry"
        };

        // =============================================================
        // ① GET  /api/Values
        //    Action Verb: [HttpGet]
        //    Purpose    : Retrieve ALL records (READ)
        //    HTTP Status: 200 OK  with the list in the response body
        // =============================================================
        /// <summary>Returns the complete list of values.</summary>
        [HttpGet]
        public IActionResult Get()
        {
            // Ok() wraps the payload and sets HTTP 200 OK
            return Ok(_values);
        }

        // =============================================================
        // ② GET  /api/Values/{id}
        //    Action Verb: [HttpGet("{id}")]
        //    Purpose    : Retrieve ONE record by index (READ by ID)
        //    HTTP Status: 200 OK  | 400 Bad Request | 404 Not Found
        // =============================================================
        /// <summary>Returns a single value by its zero-based index.</summary>
        /// <param name="id">Zero-based index into the values list.</param>
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            // ── Guard: validate input ─────────────────────────────
            if (id < 0)
            {
                // BadRequest() → 400 Bad Request (client sent invalid data)
                return BadRequest("ID must be a non-negative integer.");
            }

            if (id >= _values.Count)
            {
                // NotFound() → 404 Not Found (resource does not exist)
                return NotFound($"No value found at index {id}.");
            }

            // Ok() → 200 OK with the single value
            return Ok(_values[id]);
        }

        // =============================================================
        // ③ POST  /api/Values
        //    Action Verb: [HttpPost]
        //    Purpose    : Create / Add a new record (CREATE)
        //    Body       : Raw string value sent as application/json
        //    HTTP Status: 201 Created  | 400 Bad Request
        // =============================================================
        /// <summary>Adds a new value to the list.</summary>
        /// <param name="value">The string to add (sent in the request body as JSON).</param>
        [HttpPost]
        public IActionResult Post([FromBody] string value)
        {
            // ── Guard: validate body ──────────────────────────────
            if (string.IsNullOrWhiteSpace(value))
            {
                return BadRequest("Value cannot be empty.");
            }

            _values.Add(value);

            // CreatedAtAction() → 201 Created
            // • Sets the Location header pointing to the GET endpoint
            // • Follows REST best practices for POST responses
            return CreatedAtAction(
                nameof(Get),                          // action name for Location header
                new { id = _values.Count - 1 },      // route values
                value                                 // response body
            );
        }

        // =============================================================
        // ④ PUT  /api/Values/{id}
        //    Action Verb: [HttpPut("{id}")]
        //    Purpose    : Update an existing record (UPDATE)
        //    Body       : New string value sent as application/json
        //    HTTP Status: 204 No Content | 400 Bad Request | 404 Not Found
        // =============================================================
        /// <summary>Replaces the value at the given index.</summary>
        /// <param name="id">Zero-based index of the value to update.</param>
        /// <param name="value">The replacement string (sent in the request body).</param>
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] string value)
        {
            if (id < 0 || id >= _values.Count)
            {
                return NotFound($"No value found at index {id}.");
            }

            if (string.IsNullOrWhiteSpace(value))
            {
                return BadRequest("Value cannot be empty.");
            }

            _values[id] = value;

            // NoContent() → 204 No Content
            // Standard REST response for a successful PUT
            // (the client already knows what was sent, no body needed)
            return NoContent();
        }

        // =============================================================
        // ⑤ DELETE  /api/Values/{id}
        //    Action Verb: [HttpDelete("{id}")]
        //    Purpose    : Remove a record (DELETE)
        //    HTTP Status: 204 No Content | 404 Not Found
        // =============================================================
        /// <summary>Removes the value at the given index.</summary>
        /// <param name="id">Zero-based index of the value to delete.</param>
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (id < 0 || id >= _values.Count)
            {
                return NotFound($"No value found at index {id}.");
            }

            _values.RemoveAt(id);

            // NoContent() → 204 No Content
            return NoContent();
        }
    }
}
