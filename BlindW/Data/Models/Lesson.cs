using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlindW.Data.Models
{
    public class Lesson
    {
        [Key]
        public int LessonId { get; set; }

        [Required]
        public int LevelId { get; set; }

        [ForeignKey(nameof(LevelId))]
        public Level Level { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string LessonText { get; set; } = string.Empty;

        public int Order { get; set; }

        public ICollection<UserLessonProgress> UserProgresses { get; set; } = new List<UserLessonProgress>();
    }
}