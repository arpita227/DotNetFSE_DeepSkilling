using FiltersDemo.Models;

namespace FiltersDemo.Models
{
    /// <summary>
    /// Represents an Employee record as defined in Exercise 3.
    /// Structure matches the spec exactly.
    /// </summary>
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int Salary { get; set; }
        public bool Permanent { get; set; }
        public Department Department { get; set; } = new();
        public List<Skill> Skills { get; set; } = new();
        public DateTime DateOfBirth { get; set; }
    }
}
