using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlindW.Data.Models
{
    public class UserLessonProgress
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public int LessonId { get; set; }

        [ForeignKey(nameof(UserId))]
        public User User { get; set; } = null!;

        [ForeignKey(nameof(LessonId))]
        public Lesson Lesson { get; set; } = null!;

        [Required]
        public bool IsCompleted { get; set; }

        public DateTime? CompletedAt { get; set; }
    }
}