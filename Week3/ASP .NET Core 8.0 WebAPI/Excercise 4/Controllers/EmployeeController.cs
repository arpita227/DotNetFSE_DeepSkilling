// ============================================================
// EmployeeController.cs  –  Exercise 4  (Week 3)
// ============================================================
//
// CONCEPTS DEMONSTRATED:
//
//  ① [FromBody]  – reads the updated Employee JSON from the
//                  HTTP request body (NOT from the query string).
//                  Required for complex objects sent via POST/PUT.
//
//  ② Custom model class – Employee (with nested Department &
//                  Skills) extracted via [FromBody] attribute.
//
//  ③ Hardcoded seed data – GetStandardEmployeeList() private
//                  helper provides in-memory employee records
//                  used for all read/update/delete operations.
//
//  ④ ActionResult<T> return type – allows us to return both
//                  a typed body (Employee) AND HTTP status codes
//                  (BadRequest, Ok, etc.) from the same method.
//
//  ⑤ PUT Validation rules (Exercise 4 spec):
//     • id <= 0              → 400 BadRequest "Invalid employee id"
//     • id > 0, not in list  → 400 BadRequest "Invalid employee id"
//     • id valid             → update list, return updated employee
//
// ============================================================

using CrudDemo.Models;
using Microsoft.AspNetCore.Mvc;

namespace CrudDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        // ── In-memory employee list ──────────────────────────────
        // Seeded once per controller lifetime via private helper.
        // In a real app this would be replaced by a database context.
        private readonly List<Employee> _employees;

        public EmployeeController()
        {
            _employees = GetStandardEmployeeList();
        }

        // =============================================================
        // PRIVATE HELPER  –  GetStandardEmployeeList
        // Returns a pre-seeded List<Employee> with hardcoded data.
        // Used as the source for all CRUD operations in Exercise 4.
        // =============================================================
        private List<Employee> GetStandardEmployeeList()
        {
            return new List<Employee>
            {
                new Employee
                {
                    Id          = 1,
                    Name        = "Alice Johnson",
                    Salary      = 85000,
                    Permanent   = true,
                    DateOfBirth = new DateTime(1990, 5, 14),
                    Department  = new Department { DepartmentId = 1, DepartmentName = "Engineering" },
                    Skills      = new List<Skill>
                    {
                        new Skill { SkillId = 1, SkillName = "C#",           ExperienceYears = 6 },
                        new Skill { SkillId = 2, SkillName = "ASP.NET Core", ExperienceYears = 4 }
                    }
                },
                new Employee
                {
                    Id          = 2,
                    Name        = "Bob Smith",
                    Salary      = 72000,
                    Permanent   = false,
                    DateOfBirth = new DateTime(1993, 11, 3),
                    Department  = new Department { DepartmentId = 2, DepartmentName = "Marketing" },
                    Skills      = new List<Skill>
                    {
                        new Skill { SkillId = 3, SkillName = "SEO",        ExperienceYears = 3 },
                        new Skill { SkillId = 4, SkillName = "Google Ads", ExperienceYears = 2 }
                    }
                },
                new Employee
                {
                    Id          = 3,
                    Name        = "Carol White",
                    Salary      = 91000,
                    Permanent   = true,
                    DateOfBirth = new DateTime(1988, 7, 22),
                    Department  = new Department { DepartmentId = 1, DepartmentName = "Engineering" },
                    Skills      = new List<Skill>
                    {
                        new Skill { SkillId = 5, SkillName = "Azure",         ExperienceYears = 5 },
                        new Skill { SkillId = 6, SkillName = "Microservices", ExperienceYears = 4 }
                    }
                }
            };
        }

        // =============================================================
        // GET  /api/Employee
        // Returns the full list of employees.
        // =============================================================

        /// <summary>Returns all employees from the hardcoded list.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Employee>), StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<Employee>> GetAll()
        {
            return Ok(_employees);
        }

        // =============================================================
        // GET  /api/Employee/{id}
        // Returns a single employee by ID.
        // =============================================================

        /// <summary>Returns a single employee by their ID.</summary>
        /// <param name="id">The employee ID from the route.</param>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Employee), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<Employee> GetById(int id)
        {
            var emp = _employees.FirstOrDefault(e => e.Id == id);
            if (emp is null)
                return NotFound($"Employee with ID {id} was not found.");

            return Ok(emp);
        }

        // =============================================================
        // POST  /api/Employee
        //
        // [FromBody] – binds the JSON request body to the Employee
        // parameter. Without [FromBody] ASP.NET Core would try to bind
        // from the query string / route, which fails for complex objects.
        //
        // Postman usage:
        //   Method  : POST
        //   URL     : http://localhost:5004/api/Employee
        //   Headers : Content-Type: application/json
        //   Body    : (raw JSON)
        //   {
        //     "id": 4,
        //     "name": "David Brown",
        //     "salary": 65000,
        //     "permanent": true,
        //     "dateOfBirth": "1995-03-18",
        //     "department": { "departmentId": 3, "departmentName": "HR" },
        //     "skills": [
        //       { "skillId": 7, "skillName": "Recruitment", "experienceYears": 2 }
        //     ]
        //   }
        // =============================================================

        /// <summary>Creates a new employee. Reads the employee data from the JSON request body.</summary>
        /// <param name="employee">
        /// Employee object sent as JSON in the request body.
        /// [FromBody] binds it from the HTTP body, NOT from the query string.
        /// </param>
        [HttpPost]
        [ProducesResponseType(typeof(Employee), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<Employee> Create([FromBody] Employee employee)
        {
            if (employee is null)
                return BadRequest("Employee data is required in the request body.");

            if (_employees.Any(e => e.Id == employee.Id))
                return BadRequest($"Employee with ID {employee.Id} already exists.");

            _employees.Add(employee);
            return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
        }

        // =============================================================
        // PUT  /api/Employee/{id}
        //
        // EXERCISE 4 FOCUS – Update an existing employee via HTTP PUT.
        //
        // [FromBody] extracts the updated Employee data from the JSON
        // request body and binds it to the 'updated' parameter.
        //
        // VALIDATION RULES (as per Exercise 4 spec):
        //   ① id <= 0                           → BadRequest "Invalid employee id"
        //   ② id > 0 but not found in the list  → BadRequest "Invalid employee id"
        //   ③ id valid                           → apply updates, return updated employee
        //
        // Return type: ActionResult<Employee>
        //   • Strongly-typed → Swagger shows the Employee schema for 200
        //   • Also allows returning BadRequest (400) without a body type
        //
        // Postman usage:
        //   Method  : PUT
        //   URL     : http://localhost:5004/api/Employee/1
        //   Headers : Content-Type: application/json
        //   Body    : (raw JSON)
        //   {
        //     "id": 1,
        //     "name": "Alice Johnson (Updated)",
        //     "salary": 95000,
        //     "permanent": true,
        //     "dateOfBirth": "1990-05-14",
        //     "department": { "departmentId": 1, "departmentName": "Engineering" },
        //     "skills": [
        //       { "skillId": 1, "skillName": "C#",            "experienceYears": 8 },
        //       { "skillId": 2, "skillName": "ASP.NET Core",  "experienceYears": 6 },
        //       { "skillId": 9, "skillName": "Azure DevOps",  "experienceYears": 2 }
        //     ]
        //   }
        // =============================================================

        /// <summary>
        /// Updates an existing employee's details using data from the JSON request body.
        /// </summary>
        /// <remarks>
        /// <b>Validation Rules:</b><br/>
        /// • If <paramref name="id"/> is ≤ 0 → returns 400 BadRequest with "Invalid employee id".<br/>
        /// • If <paramref name="id"/> is &gt; 0 but not found in the list → returns 400 BadRequest with "Invalid employee id".<br/>
        /// • If valid → updates the hardcoded employee list and returns the updated employee.
        /// </remarks>
        /// <param name="id">Employee ID passed as a route parameter (e.g. /api/Employee/1).</param>
        /// <param name="updated">
        /// Updated employee data extracted from the HTTP request body using [FromBody].
        /// Must be valid JSON matching the Employee model.
        /// </param>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Employee), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string),   StatusCodes.Status400BadRequest)]
        public ActionResult<Employee> Update(int id, [FromBody] Employee updated)
        {
            // ── Validation Rule ①: id must be greater than 0 ────────────
            // A value of 0 or negative is never a valid employee id.
            if (id <= 0)
                return BadRequest("Invalid employee id");

            // ── Validation Rule ②: id must exist in the hardcoded list ──
            // Even if id > 0, it might not correspond to any employee record.
            var emp = _employees.FirstOrDefault(e => e.Id == id);
            if (emp is null)
                return BadRequest("Invalid employee id");

            // ── Validation Rule ③: Valid id – apply the update ──────────
            // Overwrite every field of the matched employee with the
            // values extracted from the [FromBody] JSON payload.
            emp.Name        = updated.Name;
            emp.Salary      = updated.Salary;
            emp.Permanent   = updated.Permanent;
            emp.DateOfBirth = updated.DateOfBirth;
            emp.Department  = updated.Department;
            emp.Skills      = updated.Skills;

            // Filter the list for the matching id and return the updated record.
            // Using FirstOrDefault again ensures we return the live reference
            // (which is the same object we just mutated above).
            var updatedEmployee = _employees.FirstOrDefault(e => e.Id == id);
            return Ok(updatedEmployee);
        }

        // =============================================================
        // DELETE  /api/Employee/{id}
        // Removes an employee from the hardcoded list.
        //
        // Uses hardcoded data: the employee to delete is located
        // from the in-memory list seeded by GetStandardEmployeeList().
        //
        // Postman usage:
        //   Method : DELETE
        //   URL    : http://localhost:5004/api/Employee/2
        // =============================================================

        /// <summary>Deletes an employee by ID from the hardcoded list.</summary>
        /// <param name="id">The ID of the employee to delete.</param>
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
