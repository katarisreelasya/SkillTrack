using System.ComponentModel.DataAnnotations;

namespace SkillTrackPro.Models
{
    public class Skill
    {
        [Key]
        public int Id { get; set; }   // Primary Key

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Level { get; set; } = "Beginner"; // Beginner, Intermediate, Proficient

        [Range(0, 100)]
        public int Progress { get; set; } = 0; // Percentage (0–100)
        public int ProgressLogs { get; internal set; }
    }
}
