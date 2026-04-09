namespace BlindW.DTOs.Lessons
{
    public class LessonDto
    {
        public int LessonId { get; set; }
        public int LevelId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string LessonText { get; set; } = string.Empty;
        public int Order { get; set; }
        public bool IsCompleted { get; set; }
    }
}