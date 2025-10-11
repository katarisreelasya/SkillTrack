using System.ComponentModel.DataAnnotations;

namespace SkillTrackPro.Models
{
    public class UserProfile
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [StringLength(100)]
        public string? FullName { get; set; }

        [StringLength(200)]
        public string? Bio { get; set; }

        [Url]
        public string? AvatarUrl { get; set; }
        public string Email { get; set; } = string.Empty;
        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        [StringLength(100)]
        public string? Profession { get; set; }

        public string? Interests { get; set; }
    }
}
