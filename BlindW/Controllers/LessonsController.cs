using BlindW.Data;
using BlindW.Data.Models;
using BlindW.DTOs.Lessons;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlindW.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class LessonsController : ControllerBase
    {
        private readonly DataContext _context;
        private readonly UserManager<User> _userManager;

        public LessonsController(DataContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet("levels")]
        public async Task<IActionResult> GetLevels()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var levels = await _context.Levels
                .Include(l => l.Lessons)
                .OrderBy(l => l.Order)
                .ThenBy(l => l.LevelId)
                .ToListAsync();

            var userProgress = await _context.UserLessonProgresses
                .Where(p => p.UserId == user.Id)
                .ToListAsync();

            var result = new List<LevelWithLessonsDto>();

            for (int i = 0; i < levels.Count; i++)
            {
                var level = levels[i];

                bool isUnlocked = i == 0;

                if (i > 0)
                {
                    var previousLevel = levels[i - 1];
                    var previousLessonIds = previousLevel.Lessons
                        .Select(x => x.LessonId)
                        .ToList();

                    isUnlocked = previousLessonIds.All(lessonId =>
                        userProgress.Any(p => p.LessonId == lessonId && p.IsCompleted));
                }

                var lessonDtos = level.Lessons
                    .OrderBy(x => x.Order)
                    .ThenBy(x => x.LessonId)
                    .Select(lesson => new LessonDto
                    {
                        LessonId = lesson.LessonId,
                        LevelId = lesson.LevelId,
                        Title = lesson.Title,
                        LessonText = lesson.LessonText,
                        Order = lesson.Order,
                        IsCompleted = userProgress.Any(p => p.LessonId == lesson.LessonId && p.IsCompleted)
                    })
                    .ToList();

                result.Add(new LevelWithLessonsDto
                {
                    LevelId = level.LevelId,
                    LevelName = level.LevelName,
                    LevelDescription = level.LevelDescription,
                    Order = level.Order,
                    IsUnlocked = isUnlocked,
                    CompletedLessonsCount = lessonDtos.Count(x => x.IsCompleted),
                    TotalLessonsCount = lessonDtos.Count,
                    Lessons = lessonDtos
                });
            }

            return Ok(result);
        }

        [HttpGet("{lessonId:int}")]
        public async Task<IActionResult> GetLesson(int lessonId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var lesson = await _context.Lessons
                .Include(l => l.Level)
                .FirstOrDefaultAsync(l => l.LessonId == lessonId);

            if (lesson == null)
                return NotFound(new { message = "Урок не найден" });

            var levels = await _context.Levels
                .Include(l => l.Lessons)
                .OrderBy(l => l.Order)
                .ThenBy(l => l.LevelId)
                .ToListAsync();

            var userProgress = await _context.UserLessonProgresses
                .Where(p => p.UserId == user.Id)
                .ToListAsync();

            var currentLevelIndex = levels.FindIndex(x => x.LevelId == lesson.LevelId);
            if (currentLevelIndex == -1)
                return BadRequest(new { message = "Уровень урока не найден" });

            bool isUnlocked = currentLevelIndex == 0;

            if (currentLevelIndex > 0)
            {
                var previousLevel = levels[currentLevelIndex - 1];
                var previousLessonIds = previousLevel.Lessons
                    .Select(x => x.LessonId)
                    .ToList();

                isUnlocked = previousLessonIds.All(id =>
                    userProgress.Any(p => p.LessonId == id && p.IsCompleted));
            }

            if (!isUnlocked)
                return StatusCode(403, new { message = "Этот урок пока заблокирован" });

            var dto = new LessonDto
            {
                LessonId = lesson.LessonId,
                LevelId = lesson.LevelId,
                Title = lesson.Title,
                LessonText = lesson.LessonText,
                Order = lesson.Order,
                IsCompleted = userProgress.Any(p => p.LessonId == lesson.LessonId && p.IsCompleted)
            };

            return Ok(dto);
        }

        [HttpPost("complete")]
        public async Task<IActionResult> CompleteLesson([FromBody] CompleteLessonRequest request)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var lesson = await _context.Lessons
                .FirstOrDefaultAsync(x => x.LessonId == request.LessonId);

            if (lesson == null)
                return NotFound(new { message = "Урок не найден" });

            var progress = await _context.UserLessonProgresses
                .FirstOrDefaultAsync(x => x.UserId == user.Id && x.LessonId == request.LessonId);

            if (progress == null)
            {
                progress = new UserLessonProgress
                {
                    UserId = user.Id,
                    LessonId = request.LessonId,
                    IsCompleted = true,
                    CompletedAt = DateTime.UtcNow
                };

                _context.UserLessonProgresses.Add(progress);
            }
            else
            {
                progress.IsCompleted = true;
                progress.CompletedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            return Ok(new { message = "Урок завершён" });
        }
    }
}