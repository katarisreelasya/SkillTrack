using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkillTrackPro.Models
{
    public class Note
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        [Url]
        public string? ReferenceLink { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // 🔗 Relation to Skill (optional)
        public int? SkillId { get; set; }
        [ForeignKey("SkillId")]
        public Skill? Skill { get; set; }

        // 🔗 Relation to User
        public string UserId { get; set; } = string.Empty;
    }
}
