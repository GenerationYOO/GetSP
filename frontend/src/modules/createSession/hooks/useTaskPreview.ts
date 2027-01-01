import { useEffect, useState } from "react";
import { useNavigate, useLocation } from "react-router-dom";
import { isAxiosError } from "axios";
import type { ImportPreviewResponse, ImportedTask } from "../models/createSessionForm";
import type { TaskPreviewLocationState } from "../models/taskPreview";
import { createSession, createSessionGuest } from "../api/createSession";
import { saveGuestToken } from "../../../shared/api/authToken";
import { useAuth } from "../../../shared/auth/useAuth";
import { MOCK_TASK_PREVIEW_LOCATION_STATE } from "../models/mockTaskPreview";


const PREVIEW_STORAGE_KEY = "getsp:task-preview";

export function useTaskPreview() {
  const navigate = useNavigate();
  const location = useLocation();
  const { status } = useAuth();
  const [state] = useState<TaskPreviewLocationState | null>(() => {
    if (import.meta.env.DEV) {
      return MOCK_TASK_PREVIEW_LOCATION_STATE;
    }

    const navigationState =
      location.state as TaskPreviewLocationState | null;

    try {
      const saved = sessionStorage.getItem(PREVIEW_STORAGE_KEY);

      if (saved) {
        const savedState = JSON.parse(saved) as TaskPreviewLocationState;

        if (
          !navigationState ||
          savedState.data.importId === navigationState.data.importId
        ) {
          return savedState;
        }
      }
    } catch (error) {
      console.error("Не удалось восстановить предпросмотр задач:", error);
    }

    return navigationState;
  });
  const VIEW_MODE_STORAGE_KEY = "getsp:task-preview-view-mode";
  const [viewMode, setViewMode] = useState<"cards" | "table">(() => {
    const savedMode = sessionStorage.getItem(VIEW_MODE_STORAGE_KEY);
    return savedMode === "table" ? "table" : "cards";
  })
  const [selectedTask, setSelectedTask] = useState<ImportedTask | null>(null);
  const [formError, setFormError] = useState<string>();
  const [isSelectTaskYouTrack, setIsSelectTaskYouTrack] = useState<boolean>(false);
  const [isSelectSystemGrading, setIsSelectSystemGrading] = useState(true);
  const [isYouTrackImport, setIsYouTrackImport] = useState<boolean | null>(state?.importSource === "youtrack" ? true : false);
  const [data, setData] = useState<ImportPreviewResponse>(
    state?.data ?? {
      importId: "",
      tasks: [],
      warnings: [],
    }
  );
  const [taskToDelete, setTaskToDelete] = useState<ImportedTask | null>(null);

  useEffect(() => {
    sessionStorage.setItem(VIEW_MODE_STORAGE_KEY, viewMode);
  }, [viewMode]);

  useEffect(() => {
    if (!state)
      return;

    try {
      sessionStorage.setItem(
        PREVIEW_STORAGE_KEY,
        JSON.stringify({ ...state, data })
      );
    } catch (error) {
      console.error("Не удалось сохранить предпросмотр задач:", error);
    }
  }, [state, data]);

  function switchViewMode(mode: "cards" | "table") {
    setViewMode(mode);
  }

  function handleSelectSystemGrading() {
    setIsSelectSystemGrading(false);
  }

  function removeTask(externalId: string) {
    setData((current) => ({
      ...current,
      tasks: current.tasks.filter((task) => task.externalId !== externalId),
    }));
  }

  function requestDelete(task: ImportedTask) {
    setTaskToDelete(task);
  }

  function cancelDelete() {
    setTaskToDelete(null);
  }

  function confirmDelete() {
    if (!taskToDelete) return;

    removeTask(taskToDelete.externalId);
    setTaskToDelete(null);
  }

  function openTask(task: ImportedTask) {
    setSelectedTask(task);
  }

  function closeTask() {
    setSelectedTask(null);
  }

  function saveTask(updatedTask: ImportedTask) {
    setData((current) => ({
      ...current,
      tasks: current.tasks.map((task) =>
        task.externalId === updatedTask.externalId
          ? updatedTask
          : task
      ),
    }));

    setSelectedTask(null);
  }

  function goBack() {
    navigate("/create-session");
  }

  async function handleCreateSession(name: string) {
    if (!state) {
      console.error("Нет данных для создания сессии.");
      setFormError("Нет данных для создания сессии.");
      return;
    }

    setFormError(undefined);

    if (status === "loading") {
      setFormError("Подождите, проверяем статус авторизации.");
      return;
    }

    const form = {
      name,
      importId: data.importId,
      tasks: data.tasks,
    };

    try {
      if (status === "authenticated") {
        const response = await createSession(form);
        sessionStorage.removeItem(PREVIEW_STORAGE_KEY);
        navigate(`/sessions/${response.sessionId}`, {
          state: { kind: "created", session: response },
        });
        return;
      }

      if (!state.guestProfile) {
        setFormError("Не найден профиль гостя. Вернитесь и заполните его.");
        return;
      }

      const response = await createSessionGuest({
        ...form,
        ...state.guestProfile,
      });
      saveGuestToken(response.inviteCode, response.accessToken, response.sessionId);
      sessionStorage.removeItem(PREVIEW_STORAGE_KEY);
      navigate(`/sessions/${response.sessionId}`, {
        state: {
          kind: "created",
          session: response,
          participantId: response.participantId,
        },
      });
    } catch (error) {
      console.error("Ошибка при создании сессии:", error);

      if (isAxiosError(error)) {
        const responseData = error.response?.data as
          | { message?: string; detail?: string; title?: string }
          | undefined;

        setFormError(
          responseData?.detail ||
          responseData?.message ||
          responseData?.title ||
          "Не удалось создать сессию."
        );
      } else {
        setFormError("Не удалось создать сессию.");
      }
    }
  }

  function handleSelectTaskYouTrack() {
    setIsYouTrackImport(false);
    setIsSelectTaskYouTrack(true);
  }

  return {
    viewMode,
    state,
    sessionName: state?.sessionName ?? "",
    selectedTask,
    isSelectSystemGrading,
    data,
    formError,
    taskToDelete,
    isYouTrackImport,
    isSelectTaskYouTrack,
    requestDelete,
    cancelDelete,
    confirmDelete,
    switchViewMode,
    handleSelectSystemGrading,
    handleSelectTaskYouTrack,
    openTask,
    closeTask,
    saveTask,
    goBack,
    handleCreateSession,
  };
}