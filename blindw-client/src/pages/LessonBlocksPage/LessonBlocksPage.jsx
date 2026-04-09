import { useNavigate } from "react-router-dom";

export default function LessonBlocksPage() {
  const navigate = useNavigate();

  return (
    <div style={{ maxWidth: 900, margin: "0 auto", padding: 24 }}>
      <h1>Выбор блока</h1>
      <p>Выбери блок уроков, который хочешь проходить.</p>

      <div style={{ display: "grid", gap: 16, marginTop: 24 }}>
        <button
          onClick={() => navigate("/levels/ru")}
          style={{
            padding: 20,
            fontSize: 18,
            borderRadius: 12,
            border: "1px solid #444",
            cursor: "pointer"
          }}
        >
          Русский блок
        </button>

        <button
          onClick={() => navigate("/levels/en")}
          style={{
            padding: 20,
            fontSize: 18,
            borderRadius: 12,
            border: "1px solid #444",
            cursor: "pointer"
          }}
        >
          English block
        </button>
      </div>
    </div>
  );
}