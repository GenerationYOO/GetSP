import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { isAxiosError } from "axios";
import { previewImport } from "../api/importPreview";
import { validateForm } from "../models/createSessionValidate";
import type { ImportFormErrors } from "../models/createSessionForm";
import { useAuth } from "../../../shared/auth/useAuth";

export type GuestProfile = {
  guestName: string;
  avatarColor: string;
};

export function useCreateSessionForm() {
  const navigate = useNavigate();
  const { status } = useAuth();

  const [sessionName, setSessionName] = useState("");
  const [file, setFile] = useState<File | null>(null);
  const [youTrackLink, setYouTrackLink] = useState("");
  const [errors, setErrors] = useState<ImportFormErrors>({});
  const [formError, setFormError] = useState<string>();
  const [isImporting, setIsImporting] = useState(false);
  const [isGuestModalOpen, setIsGuestModalOpen] = useState(false);

  const canImport = Boolean(
    sessionName.trim() &&
    (file || youTrackLink.trim())
  );

  async function handleImport(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();

    if (isImporting || status === "loading") {
      return;
    }

    const result = validateForm({
      sessionName,
      file,
      youTrackLink,
    });

    setErrors(result.errors);

    if (!result.isValid) {
      return;
    }

    if (!file) {
      setFormError("Импорт по ссылке YouTrack пока не поддерживается");
      return;
    }

    if (status !== "authenticated") {
      setIsGuestModalOpen(true);
      return;
    }

    await importTasks();
  }

  async function importTasks(guestProfile?: GuestProfile) {
    if (!file) {
      setFormError("Выберите файл для импорта");
      return;
    }

    try {
      setIsImporting(true);
      setFormError(undefined);

      const data = await previewImport(file);

      navigate("/create-session/preview", {
        state: {
          sessionName,
          data,
          guestProfile,
        },
      });
    } catch (error) {
      if (isAxiosError(error)) {
        const status = error.response?.status;
        const data = error.response?.data as
          | { message?: string; detail?: string; title?: string }
          | undefined;

        const backendMessage =
          data?.detail ||
          data?.message ||
          data?.title;

        if (status === 400) {
          setErrors((prev) => ({
            ...prev,
            file: backendMessage || "Не удалось проверить файл",
          }));
        } else if (status === 404) {
          setFormError("Сервис импорта задач не найден");
        } else {
          setFormError(
            backendMessage || "Не удалось импортировать файл"
          );
        }
      } else {
        setFormError("Не удалось импортировать файл");
      }

      console.error("Ошибка импорта:", error);
    } finally {
      setIsImporting(false);
    }
  }

  async function continueAsGuest(profile: {
    guestName: string;
    avatarColor: string;
  }) {
    if (!profile.guestName.trim()) {
      return;
    }

    setIsGuestModalOpen(false);
    await importTasks({
      guestName: profile.guestName.trim(),
      avatarColor: profile.avatarColor,
    });
  }

  function handleSessionNameChange(value: string) {
    setSessionName(value);
    setFormError(undefined);

    if (errors.name) {
      setErrors((prev) => ({
        ...prev,
        name: value.trim() ? undefined : prev.name,
      }));
    }
  }

  function handleFileSelect(selectedFile: File | null) {
    setFile(selectedFile);
    setFormError(undefined);
    setErrors((prev) => ({
      ...prev,
      file: undefined,
    }));

    if (selectedFile) {
      setYouTrackLink("");
    }
  }

  function handleYouTrackLinkChange(value: string) {
    setYouTrackLink(value);
    setFormError(undefined);
    setErrors((prev) => ({
      ...prev,
      youTrackLink: undefined,
    }));

    if (value.trim()) {
      setFile(null);
    }
  }

  async function handlePasteYouTrackLink() {
    if (file) {
      return;
    }

    try {
      const text = await navigator.clipboard.readText();

      if (text.trim()) {
        setYouTrackLink(text.trim());
        setFile(null);
      }
    } catch {
      setFormError("Не удалось прочитать буфер обмена");
    }
  }

  return {
    sessionName,
    file,
    youTrackLink,
    errors,
    formError,
    canImport,
    isGuestModalOpen,
    isImporting,
    setIsGuestModalOpen,
    continueAsGuest,
    importTasks,
    handleImport,
    handlePasteYouTrackLink,
    handleSessionNameChange,
    handleFileSelect,
    handleYouTrackLinkChange,
  };
}
