import { useState } from "react";
import type { FormEvent } from "react";
import { useNavigate } from "react-router-dom";
import { isAxiosError } from "axios";
import { previewImport } from "../api/importPreview";
import { validateForm } from "../models/createSessionValidate";
import type {
  ImportFormErrors,
  ImportPreviewResponse,
} from "../models/createSessionForm";
import { useAuth } from "../../../shared/auth/useAuth";

export type GuestProfile = {
  guestName: string;
  avatarColor: string;
};

type ValidatedPreview = {
  file: File;
  data: ImportPreviewResponse;
};

export function useCreateSessionForm() {
  const navigate = useNavigate();
  const { status } = useAuth();

  const [sessionName, setSessionName] = useState("");
  const [sourceType, setSourceType] = useState<"file" | "youtrack">("file");
  const [file, setFile] = useState<File | null>(null);
  const [youTrackLink, setYouTrackLink] = useState("");
  const [youTrackToken, setYouTrackToken] = useState("");
  const [errors, setErrors] = useState<ImportFormErrors>({});
  const [formError, setFormError] = useState<string>();
  const [isImporting, setIsImporting] = useState(false);
  const [isGuestModalOpen, setIsGuestModalOpen] = useState(false);
  const [validatedPreview, setValidatedPreview] =
    useState<ValidatedPreview | null>(null);

  const canImport = Boolean(
    sessionName.trim() && (file || (youTrackLink.trim() && youTrackToken.trim()))
  );

  async function handleImport(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    if (isImporting || status === "loading") {
      return;
    }

    const result = validateForm({
      sessionName,
      file,
      youTrackLink,
      youTrackToken
    });

    setErrors(result.errors);

    if (!result.isValid) {
      return;
    }

    await importTasks();
  }

  async function importTasks(guestProfile?: GuestProfile) {
    if (isImporting) {
      return;
    }

    if (status === "loading") {
      setFormError("Подождите, проверяем статус авторизации.");
      return;
    }

    if (!file && !youTrackLink.trim() && !youTrackToken.trim()) {
      setFormError("Выберите файл для импорта");
      return;
    }

    try {
      setIsImporting(true);
      setFormError(undefined);
      if (file) {
        const data =
          validatedPreview?.file === file
            ? validatedPreview.data
            : await previewImport(file);

        setValidatedPreview({ file, data });

        if (status === "authenticated") {
          navigate("/create-session/preview", {
            state: {
              sessionName,
              data,
              importSource: "file",
            },
          });
          return;
        }

        if (!guestProfile) {
          setIsGuestModalOpen(true);
          return;
        }

        navigate("/create-session/preview", {
          state: {
            sessionName,
            data,
            guestProfile,
            importSource: "file",
          },
        });
      }
      else if (youTrackLink.trim() && youTrackToken.trim()) {
        navigate("/create-session/preview", {
          state: {
            sessionName,
            data: {
              importId: "",
              tasks: [],
            },
            importSource: "youtrack",
          },
        });
      }
    } catch (error) {
      handleImportError(error);
    } finally {
      setIsImporting(false);
    }
  }

  function handleImportError(error: unknown) {
    if (isAxiosError(error)) {
      const responseStatus = error.response?.status;
      const data = error.response?.data as
        | { message?: string; detail?: string; title?: string }
        | undefined;

      const backendMessage =
        data?.detail || data?.message || data?.title;

      if (responseStatus === 400) {
        setErrors((prev) => ({
          ...prev,
          file: backendMessage || "Не удалось проверить файл",
        }));
      } else if (responseStatus === 404) {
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
  }

  async function continueAsGuest(profile: GuestProfile) {
    const guestName = profile.guestName.trim();
    if (!guestName) {
      return;
    }

    setIsGuestModalOpen(false);
    await importTasks({
      guestName,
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
    setValidatedPreview(null);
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
    setValidatedPreview(null);
    setFormError(undefined);
    setErrors((prev) => ({
      ...prev,
      youTrackLink: undefined,
    }));

    if (value.trim()) {
      setFile(null);
    }
  }

  function handleYouTrackTokenChange(value: string) {
    setYouTrackToken(value);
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
        setValidatedPreview(null);
      }
    } catch {
      setFormError("Не удалось прочитать буфер обмена");
    }
  }

  function handleSourceTypeChange(type: "file" | "youtrack") {
    setFile(null);
    setYouTrackLink("");
    setValidatedPreview(null);
    setFormError(undefined);
    setYouTrackToken("");
    setErrors({});
    setSourceType(type);
  }

  return {
    sessionName,
    file,
    youTrackLink,
    errors,
    formError,
    canImport,
    isGuestModalOpen,
    sourceType,
    isImporting,
    youTrackToken,
    handleYouTrackTokenChange,
    setIsGuestModalOpen,
    continueAsGuest,
    importTasks,
    handleImport,
    handleSourceTypeChange,
    handlePasteYouTrackLink,
    handleSessionNameChange,
    handleFileSelect,
    handleYouTrackLinkChange,
  };
}
