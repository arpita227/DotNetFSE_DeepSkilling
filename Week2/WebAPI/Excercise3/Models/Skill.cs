namespace FiltersDemo.Models
{
    /// <summary>Represents a skill held by an employee.</summary>
    public class Skill
    {
        public int SkillId { get; set; }
        public string SkillName { get; set; } = string.Empty;
        public int ExperienceYears { get; set; }
    }
}
