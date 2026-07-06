// ============================================================
// EmployeeController.cs
// ============================================================
//
// EXERCISE TASKS DEMONSTRATED:
//
//  Task 2 – [Route("api/[controller]")] resolves to /api/Employee
//           Test GET /api/Employee in Postman → returns employee list
//
//  Task 3 – Change route token "[controller]" to the hard-coded
//            string "Emp" → URL becomes /api/Emp
//           See the TASK 3 NOTE comment below.
//
// ROUTE ATTRIBUTE:
//   [Route("api/[controller]")]  → uses class name minus "Controller"
//                                   i.e. "Employee"  →  /api/Employee
//   [Route("api/Emp")]           → hard-coded friendly name  →  /api/Emp
//
// NAME / ActionName:
//   [HttpGet(Name = "GetAllEmployees")]
//       The Name property gives the action a friendly name used
//       internally by CreatedAtRoute() to build the Location header.
//       It does NOT change the URL.
//
//   [ActionName("Search")]
//       Allows two methods with the same HTTP verb in one controller.
//       Without it the router cannot distinguish them.
// ============================================================

using Microsoft.AspNetCore.Mvc;
using SwaggerDemo.Models;

namespace SwaggerDemo.Controllers
{
    /// <summary>
    /// Employee controller – demonstrates Route, Name attribute,
    /// ProducesResponseType, and Postman-testable CRUD endpoints.
    /// </summary>
    [ApiController]

    // ── TASK 2: default route  →  /api/Employee ───────────────
    [Route("api/[controller]")]

    // ── TASK 3: to change the URL to /api/Emp, replace the line
    //            above with the line below and restart the app:
    // [Route("api/Emp")]
    public class EmployeeController : ControllerBase
    {
        // In-memory store (replaces a real database / repository)
        private static readonly List<Employee> _employees = new()
        {
            new Employee { Id = 1, FirstName = "Alice",   LastName = "Johnson", Department = "Engineering", Salary = 85000 },
            new Employee { Id = 2, FirstName = "Bob",     LastName = "Smith",   Department = "Marketing",   Salary = 72000 },
            new Employee { Id = 3, FirstName = "Carol",   LastName = "White",   Department = "Engineering", Salary = 91000 },
            new Employee { Id = 4, FirstName = "David",   LastName = "Brown",   Department = "HR",          Salary = 65000 },
            new Employee { Id = 5, FirstName = "Eva",     LastName = "Davis",   Department = "Finance",     Salary = 78000 }
        };

        // =============================================================
        // GET  /api/Employee
        // Name = "GetAllEmployees" → friendly name used by routing
        //   (e.g. CreatedAtRoute("GetAllEmployees", ...) in POST)
        // Postman: GET http://localhost:5000/api/Employee
        //   Expected: 200 OK with JSON array of 5 employees
        // =============================================================

        /// <summary>Returns a list of all employees.</summary>
        /// <returns>Array of Employee objects.</returns>
        [HttpGet(Name = "GetAllEmployees")]
        [ProducesResponseType(typeof(IEnumerable<Employee>), StatusCodes.Status200OK)]
        public IActionResult GetAll()
        {
            return Ok(_employees);
        }

        // =============================================================
        // GET  /api/Employee/{id}
        // =============================================================

        /// <summary>Returns a single employee by ID.</summary>
        /// <param name="id">The employee's unique ID.</param>
        [HttpGet("{id}", Name = "GetEmployeeById")]
        [ProducesResponseType(typeof(Employee), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetById(int id)
        {
            var emp = _employees.FirstOrDefault(e => e.Id == id);
            if (emp is null)
                return NotFound($"Employee with ID {id} not found.");

            return Ok(emp);
        }

        // =============================================================
        // GET  /api/Employee/search?department=Engineering
        //
        // [ActionName("Search")] allows a SECOND HttpGet action in the
        // same controller. Without this attribute the router would throw
        // an AmbiguousMatchException because two methods share [HttpGet].
        // =============================================================

        /// <summary>Searches employees by department name.</summary>
        /// <param name="department">Department to filter by.</param>
        [HttpGet("search", Name = "SearchByDepartment")]
        [ActionName("Search")]
        [ProducesResponseType(typeof(IEnumerable<Employee>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult SearchByDepartment([FromQuery] string department)
        {
            if (string.IsNullOrWhiteSpace(department))
                return BadRequest("Department query parameter is required.");

            var result = _employees
                .Where(e => e.Department.Equals(department, StringComparison.OrdinalIgnoreCase))
                .ToList();

            return Ok(result);
        }

        // =============================================================
        // POST  /api/Employee
        // Postman: POST http://localhost:5000/api/Employee
        //   Headers: Content-Type: application/json
        //   Body (raw JSON):
        //   {
        //     "id": 6,
        //     "firstName": "Frank",
        //     "lastName": "Miller",
        //     "department": "Engineering",
        //     "salary": 95000
        //   }
        //   Expected: 201 Created with Location header
        // =============================================================

        /// <summary>Creates a new employee.</summary>
        /// <param name="employee">Employee object in the request body.</param>
        [HttpPost]
        [ProducesResponseType(typeof(Employee), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult Create([FromBody] Employee employee)
        {
            if (employee is null)
                return BadRequest("Employee data is required.");

            if (_employees.Any(e => e.Id == employee.Id))
                return BadRequest($"Employee with ID {employee.Id} already exists.");

            _employees.Add(employee);

            // CreatedAtRoute uses the Name from [HttpGet("{id}", Name = "GetEmployeeById")]
            return CreatedAtRoute("GetEmployeeById", new { id = employee.Id }, employee);
        }

        // =============================================================
        // PUT  /api/Employee/{id}
        // Postman: PUT http://localhost:5000/api/Employee/1
        //   Headers: Content-Type: application/json
        //   Body: { "id": 1, "firstName": "Alice", ..., "salary": 90000 }
        //   Expected: 204 No Content
        // =============================================================

        /// <summary>Updates an existing employee.</summary>
        /// <param name="id">Employee ID (from URL).</param>
        /// <param name="updated">Updated employee data (from body).</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Update(int id, [FromBody] Employee updated)
        {
            var emp = _employees.FirstOrDefault(e => e.Id == id);
            if (emp is null)
                return NotFound($"Employee with ID {id} not found.");

            emp.FirstName  = updated.FirstName;
            emp.LastName   = updated.LastName;
            emp.Department = updated.Department;
            emp.Salary     = updated.Salary;

            return NoContent();
        }

        // =============================================================
        // DELETE  /api/Employee/{id}
        // Postman: DELETE http://localhost:5000/api/Employee/2
        //   Expected: 204 No Content
        // =============================================================

        /// <summary>Deletes an employee by ID.</summary>
        /// <param name="id">Employee ID to delete.</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Delete(int id)
        {
            var emp = _employees.FirstOrDefault(e => e.Id == id);
            if (emp is null)
                return NotFound($"Employee with ID {id} not found.");

            _employees.Remove(emp);
            return NoContent();
        }
    }
}
