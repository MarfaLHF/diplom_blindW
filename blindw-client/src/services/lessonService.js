import { api } from "./api";

export async function getLevels() {
  const response = await api.get("/api/Lessons/levels");
  return response.data;
}

export async function getLessonById(lessonId) {
  const response = await api.get(`/api/Lessons/${lessonId}`);
  return response.data;
}

export async function completeLesson(lessonId) {
  const response = await api.post("/api/Lessons/complete", { lessonId });
  return response.data;
}