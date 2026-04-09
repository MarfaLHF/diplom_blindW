using System.ComponentModel.DataAnnotations;

namespace BlindW.Data.Models
{
    public class Level
    {
        [Key]
        public int LevelId { get; set; }

        [Required]
        [MaxLength(100)]
        public string LevelName { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        public string LevelDescription { get; set; } = string.Empty;

        public int Order { get; set; }

        public ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    }
}