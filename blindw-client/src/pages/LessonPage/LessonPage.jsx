import { useEffect, useMemo, useRef, useState, useCallback } from "react";
import { useNavigate, useParams } from "react-router-dom";

import { getLessonById, completeLesson } from "../../services/lessonService";

import TextViewport from "../TestPage/components/TextViewport";
import FocusOverlay from "../TestPage/components/FocusOverlay";
import StatsBar from "../TestPage/components/StatsBar";

import { useResizeWidth } from "../TestPage/hooks/useResizeWidth";
import { useWrappedLines } from "../TestPage/hooks/useWrappedLines";
import { useTypingEngine } from "../TestPage/hooks/useTypingEngine";
import { useInputFocus } from "../TestPage/hooks/useInputFocus";
import { useTestTimer } from "../TestPage/hooks/useTestTimer";
import { useTypingMetrics } from "../TestPage/hooks/useTypingMetrics";

import {
  LINES_VISIBLE,
  FONT_SIZE,
  FONT_FAMILY,
  LINE_GAP_PX,
} from "../TestPage/styles";

export default function LessonPage() {
  const { id } = useParams();
  const navigate = useNavigate();

  const hasHandledFinishRef = useRef(false);
  const containerRef = useRef(null);
  const inputRef = useRef(null);

  const [lesson, setLesson] = useState(null);
  const [loading, setLoading] = useState(true);
  const [err, setErr] = useState("");
  const [isCompleting, setIsCompleting] = useState(false);

  const targetText = useMemo(() => {
    return lesson?.lessonText ?? "";
  }, [lesson]);

  const { hasFocus, focusInput } = useInputFocus(inputRef);
  const containerWidth = useResizeWidth(containerRef, 800);

  const loadLesson = useCallback(async () => {
    setLoading(true);
    setErr("");

    try {
      const data = await getLessonById(id);
      setLesson(data);
      hasHandledFinishRef.current = false;

      requestAnimationFrame(() => {
        inputRef.current?.focus();
      });
    } catch (error) {
      console.error("Ошибка загрузки урока:", error);
      setErr("Не удалось загрузить урок.");
      setLesson(null);
    } finally {
      setLoading(false);
    }
  }, [id]);

  const typing = useTypingEngine(targetText, {
    onRestart: async () => {
      await loadLesson();
    },
  });

  const timer = useTestTimer(typing.status);

  const metrics = useTypingMetrics({
    typedMap: typing.typedMap,
    elapsedMs: timer.elapsedMs,
  });

  useEffect(() => {
    loadLesson();
  }, [loadLesson]);

  useEffect(() => {
    if (typing.status !== "finished") {
      hasHandledFinishRef.current = false;
      return;
    }

    if (hasHandledFinishRef.current) return;
    hasHandledFinishRef.current = true;

    async function handleFinishedLesson() {
      if (!lesson) return;

      try {
        setIsCompleting(true);
        await completeLesson(lesson.lessonId);
        navigate(-1);
      } catch (error) {
        console.error("Ошибка завершения урока:", error);
      } finally {
        setIsCompleting(false);
      }
    }

    handleFinishedLesson();
  }, [typing.status, lesson, navigate]);

  const lines = useWrappedLines({
    text: targetText,
    width: containerWidth,
    fontSize: FONT_SIZE,
    fontFamily: FONT_FAMILY,
  });

  const lineStarts = useMemo(() => {
    const starts = [];
    let pos = 0;

    for (let i = 0; i < lines.length; i++) {
      starts.push(pos);
      pos += lines[i].length;
    }

    return starts;
  }, [lines]);

  const currentLineIndex = useMemo(() => {
    for (let i = lineStarts.length - 1; i >= 0; i--) {
      if (typing.typedIndex >= lineStarts[i]) return i;
    }
    return 0;
  }, [typing.typedIndex, lineStarts]);

  const windowStart = Math.max(0, currentLineIndex - 1);
  const visibleLines = lines.slice(windowStart, windowStart + LINES_VISIBLE);

  const ensureFocus = () => {
    if (typing.status !== "finished") {
      focusInput();
    }
  };

  const handleRestart = async () => {
    timer.reset();
    await loadLesson();
  };

  if (loading) {
    return <div style={{ padding: 40, fontSize: 18 }}>Загрузка…</div>;
  }

  if (err) {
    return <div style={{ padding: 40, color: "tomato" }}>{err}</div>;
  }

  if (!lesson) {
    return <div style={{ padding: 40, color: "tomato" }}>Урок не найден.</div>;
  }

  return (
    <div
      onMouseDown={ensureFocus}
      style={{
        minHeight: "100vh",
        background: "#0b0b0b",
        color: "white",
        display: "grid",
        placeItems: "center",
        padding: 24,
      }}
    >
      <div style={{ width: "min(980px, 92vw)" }}>
        <h1 style={{ margin: 0, marginBottom: 14, textAlign: "center" }}>
          BlindW — {lesson.title}
        </h1>

        <div style={{ position: "relative" }}>
          <div
            style={{
              border: "1px solid #222",
              borderRadius: 14,
              padding: 18,
              fontSize: FONT_SIZE,
              fontFamily: FONT_FAMILY,
              lineHeight: `${FONT_SIZE + LINE_GAP_PX}px`,
              userSelect: "none",
              background: "#0f0f0f",
            }}
          >
            <TextViewport
              containerRef={containerRef}
              visibleLines={visibleLines}
              windowStart={windowStart}
              lineStarts={lineStarts}
              typedIndex={typing.typedIndex}
              typedMap={typing.typedMap}
            />
          </div>

          <FocusOverlay
            show={!hasFocus && typing.status !== "finished"}
            onFocus={focusInput}
          />
        </div>

        <input
          ref={inputRef}
          autoFocus
          onKeyDown={typing.onKeyDown}
          onKeyUp={typing.onKeyUp}
          onInput={typing.onInput}
          disabled={typing.status === "finished"}
          style={{
            position: "absolute",
            opacity: 0,
            width: 1,
            height: 1,
            left: -9999,
          }}
        />

        <StatsBar
          onNewText={handleRestart}
          typedIndex={typing.typedIndex}
          total={targetText.length}
          status={typing.status}
          metrics={metrics}
          elapsedMs={timer.elapsedMs}
        />

        {isCompleting && (
          <div
            style={{
              marginTop: 12,
              textAlign: "center",
              opacity: 0.8,
              fontSize: 14,
            }}
          >
            Завершение урока...
          </div>
        )}
      </div>
    </div>
  );
}