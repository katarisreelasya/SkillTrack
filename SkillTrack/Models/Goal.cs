using System.ComponentModel.DataAnnotations;


namespace SkillTrackPro.Models
{
    public class Goal
    {
        [Key]
        public int GoalId { get; set; }


        [Required]
        public int SkillId { get; set; }
        public Skill? Skill { get; set; }


        [Required]
        [StringLength(300)]
        public string Description { get; set; } = string.Empty;


        public DateTime? Deadline { get; set; }
        public bool Completed { get; set; } = false;
    }
}