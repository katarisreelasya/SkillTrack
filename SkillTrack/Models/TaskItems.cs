using System;
using System.ComponentModel.DataAnnotations;

namespace SkillTrackPro.Models
{
    public class TaskItems
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime? DueDate { get; set; }

        [Required]
        public string Priority { get; set; } = "Normal"; 

        public bool IsCompleted { get; set; } = false;
    }
}
