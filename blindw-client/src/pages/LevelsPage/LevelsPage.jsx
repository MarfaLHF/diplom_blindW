import { useEffect, useMemo, useState } from "react";
import { Link, useParams } from "react-router-dom";
import { getLevels } from "../../services/lessonService";

export default function LevelsPage() {
  const { block } = useParams();
  const [levels, setLevels] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  useEffect(() => {
    loadLevels();
  }, []);

  async function loadLevels() {
    try {
      setLoading(true);
      setError("");
      const data = await getLevels();
      setLevels(data);
    } catch (err) {
      console.error(err);
      setError("Не удалось загрузить уровни");
    } finally {
      setLoading(false);
    }
  }

  const filteredLevels = useMemo(() => {
    if (block === "ru") {
      return levels.filter((x) => x.order < 100);
    }

    if (block === "en") {
      return levels.filter((x) => x.order >= 100);
    }

    return [];
  }, [levels, block]);

  const blockTitle = block === "ru" ? "Русский блок" : "English block";

  if (loading) return <div style={{ padding: 24 }}>Загрузка...</div>;
  if (error) return <div style={{ padding: 24 }}>{error}</div>;

  return (
    <div style={{ maxWidth: 900, margin: "0 auto", padding: 24 }}>
      <h1>{blockTitle}</h1>

      {filteredLevels.length === 0 ? (
        <p>Уровни не найдены.</p>
      ) : (
        filteredLevels.map((level) => (
          <div
            key={level.levelId}
            style={{
              border: "1px solid #333",
              borderRadius: 12,
              padding: 16,
              marginBottom: 20,
              opacity: level.isUnlocked ? 1 : 0.5
            }}
          >
            <h2>
              {level.levelName} {!level.isUnlocked && "🔒"}
            </h2>

            <p>{level.levelDescription}</p>
            <p>
              Прогресс: {level.completedLessonsCount}/{level.totalLessonsCount}
            </p>

            <div style={{ display: "flex", flexDirection: "column", gap: 10 }}>
              {level.lessons.map((lesson) => (
                <div
                  key={lesson.lessonId}
                  style={{
                    display: "flex",
                    justifyContent: "space-between",
                    alignItems: "center",
                    border: "1px solid #444",
                    borderRadius: 8,
                    padding: 12
                  }}
                >
                  <div>
                    <strong>{lesson.title}</strong>
                    <div style={{ fontSize: 14, opacity: 0.8 }}>
                      {lesson.isCompleted ? "Пройден" : "Не пройден"}
                    </div>
                  </div>

                  {level.isUnlocked ? (
                    <Link to={`/lesson/${lesson.lessonId}`}>Открыть</Link>
                  ) : (
                    <span>Недоступно</span>
                  )}
                </div>
              ))}
            </div>
          </div>
        ))
      )}
    </div>
  );
}