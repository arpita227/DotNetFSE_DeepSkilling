namespace SwaggerDemo.Models
{
    /// <summary>
    /// Represents an Employee record.
    /// </summary>
    public class Employee
    {
        /// <summary>Unique identifier for the employee.</summary>
        public int Id { get; set; }

        /// <summary>First name of the employee.</summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>Last name of the employee.</summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>Department the employee belongs to.</summary>
        public string Department { get; set; } = string.Empty;

        /// <summary>Annual salary of the employee.</summary>
        public decimal Salary { get; set; }
    }
}
