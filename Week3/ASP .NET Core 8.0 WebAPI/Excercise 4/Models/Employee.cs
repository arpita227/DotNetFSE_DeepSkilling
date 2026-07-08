namespace CrudDemo.Models
{
    /// <summary>
    /// Represents an Employee record.
    /// All properties map directly to the JSON fields sent/received via the API.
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
