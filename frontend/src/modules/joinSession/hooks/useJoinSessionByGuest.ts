import { joinGuestSession, getSessionByCode, joinSessionAsUser } from "../api/joinSession";
import { useCallback, useEffect, useRef, useState } from "react";
import { useNavigate } from "react-router-dom";
import { getApiErrorMessage } from "../../../shared/api/apiError";
import { saveGuestToken, restoreGuestToken } from "../../../shared/api/authToken";
import type { SessionDTO, JoinSessionFormError } from "../models/joinSessionForm";
import { useAuth } from "../../../shared/auth/useAuth";

const INVITE_CODE_REGEX = /^[A-HJ-NP-Z2-9]{8}$/;

function extractInviteCode(input: string): string | null {
  const value = input.trim();
  let candidate: string;

  try {
    const url = new URL(value);
    candidate = url.pathname.split("/").filter(Boolean).at(-1) ?? "";
  } catch {
    candidate = value.split(/[/?#]/).filter(Boolean).at(-1) ?? "";
  }

  const code = candidate.toUpperCase();
  return INVITE_CODE_REGEX.test(code) ? code : null;
}

export function useJoinSessionByGuest(initialInviteCode?: string) {
  const [inviteInput, setInviteInput] = useState<string>(initialInviteCode ?? "");
  const [formError, setFormError] = useState<JoinSessionFormError>({
    sessionId: "",
    guestName: ""
  });
  const [isSubmitting, setIsSubmitting] = useState<boolean>(false);
  const [isGuestModalOpen, setIsGuestModalOpen] = useState<boolean>(false);
  const autoJoinAttempted = useRef<string | null>(null);
  const { status, user } = useAuth();
  const navigate = useNavigate();

  function handleGetSessionId(input: string) {
    setInviteInput(extractInviteCode(input) ?? input.trim());
  }

  const joinAsUser = useCallback(async (code: string) => {
    setIsSubmitting(true);
    try {
      const joined = await joinSessionAsUser(code);
      const session = await getSessionByCode(code);
      const matchedParticipant = session.participants.find(
        (participant) => participant.participantId === joined.participantId
      );
      console.info("[session-role-debug] joined as user", {
        sessionId: joined.sessionId,
        participantId: joined.participantId,
        responseRole: joined.role,
        sessionParticipantRole: matchedParticipant?.role,
        sessionParticipantIsGuest: matchedParticipant?.isGuest,
      });

      navigate(`/sessions/${session.id}`, {
        state: {
          kind: "joined",
          session,
          participantName: user?.username ?? "",
          inviteCode: code,
          participantId: joined.participantId,
          role: joined.role,
        },
      });
    } catch (error) {
      setFormError((prev) => ({
        ...prev,
        sessionId: getApiErrorMessage(error) || "Не удалось подключиться",
      }));
    } finally {
      setIsSubmitting(false);
    }
  }, [navigate, user]);

  useEffect(() => {
    if (!initialInviteCode || status === "loading") return;

    const attemptKey = `${status}:${initialInviteCode}`;
    if (autoJoinAttempted.current === attemptKey) return;
    autoJoinAttempted.current = attemptKey;

    const code = extractInviteCode(initialInviteCode);
    if (!code) {
      setFormError((prev) => ({
        ...prev,
        sessionId: "Введите корректный 8-символьный код или ссылку",
      }));
      return;
    }

    setInviteInput(code);
    if (status === "unauthenticated") {
      setIsGuestModalOpen(true);
      return;
    }

    void joinAsUser(code);
  }, [initialInviteCode, joinAsUser, status]);

  async function handleJoinClick() {
    if (status === "loading" || isSubmitting) return;

    if (status === "unauthenticated") {
      setIsGuestModalOpen(true);
      return;
    }

    const code = extractInviteCode(inviteInput);
    if (!code) {
      setFormError((prev) => ({
        ...prev,
        sessionId: "Введите корректный 8-символьный код или ссылку",
      }));
      return;
    }

    await joinAsUser(code);
  }

  async function handleJoinAsGuest(profile: { guestName: string, avatarColor: string }) {
    setIsSubmitting(true);

    try {
      const validated = await validateForm(profile.guestName);
      if (!validated)
        return;
      restoreGuestToken(validated.inviteCode);
      const joined = await joinGuestSession(
        validated.inviteCode,
        profile.guestName.trim(),
        profile.avatarColor
      );
      saveGuestToken(validated.inviteCode, joined.accessToken);
      const session = await getSessionByCode(validated.inviteCode);
      const matchedParticipant = session.participants.find(
        (participant) => participant.participantId === joined.participantId
      );
      console.info("[session-role-debug] joined as guest", {
        sessionId: joined.sessionId,
        participantId: joined.participantId,
        sessionParticipantRole: matchedParticipant?.role,
        sessionParticipantIsGuest: matchedParticipant?.isGuest,
      });

      navigate(`/sessions/${joined.sessionId}`, {
        state: {
          kind: "joined",
          session,
          participantName: joined.guestName,
          inviteCode: validated.inviteCode,
          participantId: joined.participantId,
          role: matchedParticipant?.role,
        },
      });
    } catch (error) {
      setFormError((prev) => ({
        ...prev,
        guestName: getApiErrorMessage(error) || "Не удалось подключиться",
      }));
      console.error("Ошибки при подключении гостя:", error);
    } finally {
      setIsSubmitting(false);
    }
  }

  async function validateForm(name: string): Promise<{
    inviteCode: string;
    sessionInfo: SessionDTO;
  } | null> {
    if (!handleValidateFields(name))
      return null;

    const inviteCode = extractInviteCode(inviteInput);
    if (!inviteCode) {
      setFormError((prev) => ({
        ...prev,
        sessionId: "Введите корректный 8-символьный код или ссылку",
      }));
      return null;
    }

    try {
      const sessionInfo = await getSessionByCode(inviteCode);
      return { inviteCode, sessionInfo };
    } catch (error) {
      setFormError((prev) => ({
        ...prev,
        sessionId: getApiErrorMessage(error) || "Сессия не найдена",
      }));
      console.error("Ошибки при получении сессии по коду:", error);
      return null;
    }
  }

  function handleValidateFields(name: string): boolean {
    if (!inviteInput.trim()) {
      setFormError((prevError) => ({
        ...prevError,
        sessionId: "ID сессии не может быть пустым",
      }));
    }
    if (!name.trim()) {
      setFormError((prevError) => ({
        ...prevError,
        guestName: "Имя гостя не может быть пустым",
      }));
    }

    if (!inviteInput.trim() || !name.trim())
      return false;
    setFormError({
      guestName: "",
      sessionId: ""
    })
    return true;
  }

  return {
    formError,
    isSubmitting,
    isGuestModalOpen,
    handleJoinClick,
    setIsGuestModalOpen,
    setFormError,
    handleGetSessionId,
    handleJoinAsGuest,
  }
}