// ============================================================
// ValuesController.cs  –  Default controller (Exercise 2)
// ============================================================
// Kept from Exercise 1 to demonstrate Swagger listing of
// multiple controllers on the same Swagger UI page.
// ============================================================

using Microsoft.AspNetCore.Mvc;

namespace SwaggerDemo.Controllers
{
    /// <summary>
    /// Default values controller – demonstrates basic CRUD verbs.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ValuesController : ControllerBase
    {
        private static readonly List<string> _values = new() { "Value1", "Value2", "Value3" };

        /// <summary>Returns all values.</summary>
        /// <returns>List of string values.</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
        public IActionResult Get() => Ok(_values);

        /// <summary>Returns a single value by index.</summary>
        /// <param name="id">Zero-based index.</param>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Get(int id)
        {
            if (id < 0) return BadRequest("ID must be >= 0.");
            if (id >= _values.Count) return NotFound($"No value at index {id}.");
            return Ok(_values[id]);
        }

        /// <summary>Adds a new value.</summary>
        /// <param name="value">String to add (JSON body).</param>
        [HttpPost]
        [ProducesResponseType(typeof(string), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Post([FromBody] string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return BadRequest("Value cannot be empty.");
            _values.Add(value);
            return CreatedAtAction(nameof(Get), new { id = _values.Count - 1 }, value);
        }

        /// <summary>Updates a value at the given index.</summary>
        /// <param name="id">Zero-based index.</param>
        /// <param name="value">Replacement string (JSON body).</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Put(int id, [FromBody] string value)
        {
            if (id < 0 || id >= _values.Count) return NotFound($"No value at index {id}.");
            if (string.IsNullOrWhiteSpace(value)) return BadRequest("Value cannot be empty.");
            _values[id] = value;
            return NoContent();
        }

        /// <summary>Deletes the value at the given index.</summary>
        /// <param name="id">Zero-based index.</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            if (id < 0 || id >= _values.Count) return NotFound($"No value at index {id}.");
            _values.RemoveAt(id);
            return NoContent();
        }
    }
}
