// ============================================================
// EmployeeController.cs  –  Exercise 3
// ============================================================
//
// CONCEPTS DEMONSTRATED:
//
//  ① Custom model class (Employee with nested Department & Skills)
//  ② [AllowAnonymous]        – skips ASP.NET Core authentication
//  ③ [FromBody]              – reads the model from the HTTP request
//                              body (JSON) instead of query string
//  ④ [CustomAuthFilter]      – applied to the whole controller;
//                              every request must carry a valid
//                              Bearer token in the Authorization header
//  ⑤ [CustomExceptionFilter] – registered globally in Program.cs;
//                              catches any thrown exception, logs it
//                              to a file and returns 500
//  ⑥ GetStandardEmployeeList – private helper that seeds in-memory data
//  ⑦ ProducesResponseType    – tells Swagger which status codes are
//                              possible for each action
// ============================================================

using FiltersDemo.Filters;
using FiltersDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FiltersDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    // ── ④ Apply CustomAuthFilter to ALL actions in this controller ──
    // Every request must have:  Authorization: Bearer <token>
    // Remove this attribute from individual actions to exempt them.
    [CustomAuthFilter]
    public class EmployeeController : ControllerBase
    {
        // ── Seed data loaded once when the controller is first used ──
        private readonly List<Employee> _employees;

        public EmployeeController()
        {
            // Populate via the private helper method (spec requirement)
            _employees = GetStandardEmployeeList();
        }

        // =============================================================
        // PRIVATE HELPER  –  GetStandardEmployeeList
        // Returns a pre-seeded List<Employee> with realistic data.
        // Invoked in the constructor and reused across action methods.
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
                        new Skill { SkillId = 3, SkillName = "SEO",           ExperienceYears = 3 },
                        new Skill { SkillId = 4, SkillName = "Google Ads",    ExperienceYears = 2 }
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
        //
        // Return type: ActionResult<IEnumerable<Employee>>
        //   • Gives Swagger the strongly-typed schema for 200
        //   • Still lets us return BadRequest / NotFound / etc.
        //
        // [AllowAnonymous]: overrides [CustomAuthFilter] on this one
        //   action – no Authorization header needed to call it.
        //   (Useful when you want some endpoints to be public.)
        //
        // NOTE: An intentional exception is thrown here (per Task 3)
        //   to demonstrate the CustomExceptionFilter catching it.
        //   Comment out the throw line to see the normal 200 response.
        // =============================================================

        /// <summary>Returns all employees (seeded list).</summary>
        /// <remarks>
        /// This action intentionally throws an exception to demonstrate
        /// the CustomExceptionFilter. Comment out the throw to see the
        /// normal 200 OK response with the employee list.
        /// </remarks>
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IEnumerable<Employee>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public ActionResult<IEnumerable<Employee>> GetStandard()
        {
            // ── Task 3: Throw an exception to trigger CustomExceptionFilter
            // The filter will catch this, log it to Logs/exceptions.log,
            // and return a 500 response with the error detail.
            throw new InvalidOperationException(
                "Simulated server error – caught by CustomExceptionFilter.");

            // ── Normal path (unreachable while throw is active) ───────
            // return Ok(_employees);
        }

        // =============================================================
        // GET  /api/Employee/{id}
        // Returns a single employee by ID.
        // =============================================================

        /// <summary>Returns a single employee by ID.</summary>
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
        // parameter. Without [FromBody] ASP.NET Core would try to read
        // it from the query string / route data, which would fail for
        // complex objects.
        //
        // Postman usage:
        //   Method : POST
        //   URL    : http://localhost:5002/api/Employee
        //   Headers: Authorization: Bearer mytoken123
        //            Content-Type:  application/json
        //   Body (raw JSON):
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

        /// <summary>Creates a new employee. Reads the employee from the request body.</summary>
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
        // [FromBody] reads the updated Employee from the JSON body.
        // =============================================================

        /// <summary>Updates an existing employee's details.</summary>
        /// <param name="id">Employee ID (from URL route).</param>
        /// <param name="updated">Updated employee data (from JSON body).</param>
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult Update(int id, [FromBody] Employee updated)
        {
            var emp = _employees.FirstOrDefault(e => e.Id == id);
            if (emp is null)
                return NotFound($"Employee with ID {id} not found.");

            emp.Name        = updated.Name;
            emp.Salary      = updated.Salary;
            emp.Permanent   = updated.Permanent;
            emp.Department  = updated.Department;
            emp.Skills      = updated.Skills;
            emp.DateOfBirth = updated.DateOfBirth;

            return NoContent();
        }

        // =============================================================
        // DELETE  /api/Employee/{id}
        // =============================================================

        /// <summary>Deletes an employee by ID.</summary>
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
