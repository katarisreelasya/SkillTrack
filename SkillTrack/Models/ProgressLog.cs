using System.ComponentModel.DataAnnotations;


namespace SkillTrackPro.Models
{
    public class ProgressLog
    {
        [Key]
        public int ProgressLogId { get; set; }


        [Required]
        public int SkillId { get; set; }
        public Skill? Skill { get; set; }


        [Range(0, 100)]
        public int Percent { get; set; }


        public string? Note { get; set; }
        public DateTime LoggedAt { get; set; } = DateTime.UtcNow;
    }
}