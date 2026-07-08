// ============================================================
// EmployeeController.cs  –  Exercise 5  (Week 3)
// ============================================================
//
// CONCEPTS DEMONSTRATED:
//
//  ① [Authorize]  – applied to the whole controller.
//    Every request must carry a valid Bearer JWT in the
//    Authorization header.  Missing/invalid/expired token → 401.
//
//  ② Roles in [Authorize]  – Task 4:
//    [Authorize(Roles = "POC")]           → 401 (token has "Admin")
//    [Authorize(Roles = "POC,Admin")]     → 200 OK  (token has "Admin")
//
//  ③ CustomAuthFilter is REMOVED – authentication is now handled
//    by the JWT middleware configured in Program.cs, not by a
//    custom Action Filter.
//
//  ④ [FromBody]  – reads the employee payload from the HTTP body
//    for POST and PUT action methods.
//
//  ⑤ GetStandardEmployeeList – private helper that seeds the
//    hardcoded in-memory employee list used across all actions.
// ============================================================

using JwtDemo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    // ── [Authorize(Roles = "POC,Admin")] ────────────────────────
    // Task 4 – STEP-BY-STEP:
    //
    //   Step A: Set Roles = "POC"
    //     → Hit GET /api/Employee in Postman with the "Admin" token
    //     → Expect 401 Unauthorized  (token role is "Admin", not "POC")
    //
    //   Step B: Set Roles = "POC,Admin"
    //     → Hit GET /api/Employee with the same "Admin" token
    //     → Expect 200 OK  (token role "Admin" is in the allowed list)
    //
    // The comma-separated string means "Admin" OR "POC" is acceptable.
    // ────────────────────────────────────────────────────────────
    [Authorize(Roles = "POC,Admin")]
    public class EmployeeController : ControllerBase
    {
        // ── In-memory employee list ──────────────────────────────
        private readonly List<Employee> _employees;

        public EmployeeController()
        {
            _employees = GetStandardEmployeeList();
        }

        // =============================================================
        // PRIVATE HELPER  –  GetStandardEmployeeList
        // Returns a pre-seeded hardcoded List<Employee>.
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
        //
        // Task 2 – Use this endpoint in Postman:
        //   Without token   → 401 Unauthorized
        //   With valid JWT  → 200 OK + employee list
        //   With modified token → 401 Unauthorized
        //
        // Task 3 – Wait 2+ minutes after generating token:
        //   Hit this endpoint → 401 Unauthorized (token expired)
        //
        // Task 4 – Role filter demonstration:
        //   [Authorize(Roles = "POC")]        → 401 (role mismatch)
        //   [Authorize(Roles = "POC,Admin")]  → 200 OK
        // =============================================================

        /// <summary>
        /// Returns all employees. Requires a valid Bearer JWT with role 'Admin' or 'POC'.
        /// </summary>
        /// <remarks>
        /// <b>Task 2:</b> Call without a token → 401 Unauthorized.<br/>
        /// <b>Task 3:</b> Wait 2 min after token generation → 401 (expired).<br/>
        /// <b>Task 4a:</b> Change Roles to "POC" → 401 (Admin token rejected).<br/>
        /// <b>Task 4b:</b> Change Roles to "POC,Admin" → 200 OK.
        /// </remarks>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Employee>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<IEnumerable<Employee>> GetAll()
        {
            return Ok(_employees);
        }

        // =============================================================
        // GET  /api/Employee/{id}
        // Returns a single employee by ID.
        // =============================================================

        /// <summary>Returns a single employee by their ID. Requires valid JWT.</summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Employee), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<Employee> GetById(int id)
        {
            var emp = _employees.FirstOrDefault(e => e.Id == id);
            if (emp is null)
                return NotFound($"Employee with ID {id} was not found.");

            return Ok(emp);
        }

        // =============================================================
        // POST  /api/Employee
        // [FromBody] reads the new Employee from the JSON request body.
        // =============================================================

        /// <summary>Creates a new employee. Requires valid JWT.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(Employee), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<Employee> Create([FromBody] Employee employee)
        {
            if (employee is null)
                return BadRequest("Employee data is required.");

            if (_employees.Any(e => e.Id == employee.Id))
                return BadRequest($"Employee with ID {employee.Id} already exists.");

            _employees.Add(employee);
            return CreatedAtAction(nameof(GetById), new { id = employee.Id }, employee);
        }

        // =============================================================
        // PUT  /api/Employee/{id}
        // [FromBody] reads the updated Employee from the JSON body.
        // Same validation rules as Exercise 4.
        // =============================================================

        /// <summary>Updates an existing employee. Requires valid JWT.</summary>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(Employee), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(string),   StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult<Employee> Update(int id, [FromBody] Employee updated)
        {
            if (id <= 0)
                return BadRequest("Invalid employee id");

            var emp = _employees.FirstOrDefault(e => e.Id == id);
            if (emp is null)
                return BadRequest("Invalid employee id");

            emp.Name        = updated.Name;
            emp.Salary      = updated.Salary;
            emp.Permanent   = updated.Permanent;
            emp.DateOfBirth = updated.DateOfBirth;
            emp.Department  = updated.Department;
            emp.Skills      = updated.Skills;

            var updatedEmployee = _employees.FirstOrDefault(e => e.Id == id);
            return Ok(updatedEmployee);
        }

        // =============================================================
        // DELETE  /api/Employee/{id}
        // =============================================================

        /// <summary>Deletes an employee by ID. Requires valid JWT.</summary>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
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
