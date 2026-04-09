namespace BlindW.DTOs.Lessons
{
    public class LevelWithLessonsDto
    {
        public int LevelId { get; set; }
        public string LevelName { get; set; } = string.Empty;
        public string LevelDescription { get; set; } = string.Empty;
        public int Order { get; set; }
        public bool IsUnlocked { get; set; }
        public int CompletedLessonsCount { get; set; }
        public int TotalLessonsCount { get; set; }
        public List<LessonDto> Lessons { get; set; } = new();
    }
}