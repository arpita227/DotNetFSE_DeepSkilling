namespace CrudDemo.Models
{
    /// <summary>
    /// Represents a Skill held by an Employee.
    /// </summary>
    public class Skill
    {
        public int SkillId { get; set; }
        public string SkillName { get; set; } = string.Empty;
        public int ExperienceYears { get; set; }
    }
}
