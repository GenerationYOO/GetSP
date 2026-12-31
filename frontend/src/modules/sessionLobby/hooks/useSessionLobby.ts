import { HubConnectionBuilder } from "@microsoft/signalr";
import type { SessionDetailsState } from "../models/sessionDetailsState";
import { useNavigate } from "react-router-dom";
import { useEffect, useState } from "react";
import type { SessionParticipantDTO } from "../../joinSession/models/joinSessionForm";
import type { SessionTaskDto } from "../models/sessionTask";
import { getAccessToken, restoreGuestToken } from "../../../shared/api/authToken";
import {
  getSessionLobby,
  getSessionTasks,
  startSession,
  leaveSession,
  removeSessionParticipant,
} from "../api/sessionLobby";
import { getApiErrorMessage } from "../../../shared/api/apiError";
import {
  MOCK_SESSION_PARTICIPANTS,
  MOCK_SESSION_TASKS,
} from "../mocks/sessionLobbyMocks";

type LobbyParticipant = Pick<
  SessionParticipantDTO,
  "participantId" | "name" | "avatarColor" | "role"
>;

type InviteDetails = {
  inviteCode: string;
  inviteLink: string;
  qrCodeBase64: string;
};

type ParticipantJoinedEvent = {
  id: string;
  name: string;
  avatarColor: string;
  role: string;
};

type ParticipantRemovalEvent = {
  participantId: string;
};

type LobbyEvent =
  | { type: "joined"; participant: LobbyParticipant }
  | { type: "removed"; participantId: string };

function applyLobbyEvents(
  participants: LobbyParticipant[],
  events: LobbyEvent[]
): LobbyParticipant[] {
  return events.reduce((current, event) => {
    if (event.type === "joined") {
      return current.some(
        (participant) =>
          participant.participantId === event.participant.participantId
      )
        ? current
        : [...current, event.participant];
    }

    return current.filter(
      (participant) => participant.participantId !== event.participantId
    );
  }, participants);
}

export function useSessionLobby(
  navigationState: SessionDetailsState,
  useMockData = false
) {
  const navigate = useNavigate();
  const navigationKind = navigationState.kind;
  const wasCreatedHere = navigationKind === "created";
  const [isCopied, setIsCopied] = useState(false);

  const sessionId = wasCreatedHere
    ? navigationState.session.sessionId
    : navigationState.session.id;

  const initialParticipants = wasCreatedHere
    ? []
    : navigationState.session.participants ?? [];

  const [participants, setParticipants] =
    useState<LobbyParticipant[]>(() =>
      useMockData
        ? MOCK_SESSION_PARTICIPANTS.map((participant) => ({
          participantId: participant.participantId,
          name: participant.name,
          avatarColor: participant.avatarColor,
          role: participant.role,
        }))
        : initialParticipants
    );
  const currentParticipantId = navigationState.participantId;
  const isCreator =
    wasCreatedHere ||
    (navigationState.kind === "joined" &&
      navigationState.role?.toLowerCase() === "creator") ||
    participants.some(
      (participant) =>
        participant.participantId === currentParticipantId &&
        participant.role.toLowerCase() === "creator"
    );
  const [inviteDetails, setInviteDetails] = useState<InviteDetails>(() => {
    if (navigationState.kind === "created") {
      return {
        inviteCode: navigationState.session.inviteCode,
        inviteLink: navigationState.session.inviteLink,
        qrCodeBase64: navigationState.session.qrCodeBase64,
      };
    }

    return {
      inviteCode: navigationState.inviteCode,
      inviteLink: "",
      qrCodeBase64: "",
    };
  });

  const [tasks, setTasks] = useState<SessionTaskDto[]>(() =>
    useMockData ? MOCK_SESSION_TASKS : []
  );

  const [tasksLoading, setTasksLoading] = useState(!useMockData);
  const [tasksError, setTasksError] = useState<string>();
  const [sessionError, setSessionError] = useState<string>();
  const [actionError, setActionError] = useState<string>();
  const [isStarting, setIsStarting] = useState(false);
  const [isStarted, setIsStarted] = useState(false);
  const [isLeaving, setIsLeaving] = useState(false);
  const [removingParticipantId, setRemovingParticipantId] = useState<string>();
  const inviteCode =
    navigationState.kind === "created"
      ? navigationState.session.inviteCode
      : navigationState.inviteCode;

  const sessionParticipantCount =
    navigationState.kind === "joined"
      ? navigationState.session.participantCount
      : undefined;

  useEffect(() => {
    if (!useMockData) {
      restoreGuestToken(inviteCode);
    }
  }, [inviteCode, useMockData]);

  useEffect(() => {
    if (useMockData) return;

    let isCurrent = true;
    let isSyncingLobby = false;
    let queuedEvents: LobbyEvent[] = [];
    const connection = new HubConnectionBuilder()
      .withUrl("/hubs/lobby", {
        accessTokenFactory: () => {
          const accessToken = getAccessToken();
          if (!accessToken) {
            throw new Error("Нет токена авторизации для подключения к лобби.");
          }
          return accessToken;
        },
      })
      .withAutomaticReconnect()
      .build();

    function handleLobbyEvent(event: LobbyEvent) {
      if (!isCurrent) return;

      if (isSyncingLobby) {
        queuedEvents.push(event);
        return;
      }

      setParticipants((current) => applyLobbyEvents(current, [event]));
    }

    async function syncLobby() {
      const lobby = await getSessionLobby(sessionId);
      if (!isCurrent) return;

      const currentParticipant = lobby.participants.find(
        (participant) => participant.id === currentParticipantId
      );
      console.info("[session-role-debug] lobby API response", {
        sessionId,
        currentParticipantId,
        currentParticipantRole: currentParticipant?.role,
        participants: lobby.participants.map((participant) => ({
          id: participant.id,
          role: participant.role,
        })),
      });

      setInviteDetails({
        inviteCode: lobby.joinCode,
        inviteLink: lobby.inviteLink,
        qrCodeBase64: lobby.qrCodeBase64,
      });
      setParticipants(
        applyLobbyEvents(
          lobby.participants.map((participant) => ({
            participantId: participant.id,
            name: participant.name,
            avatarColor: participant.avatarColor,
            role: participant.role,
          })),
          queuedEvents
        )
      );
      queuedEvents = [];
      setIsStarted(lobby.status.toLowerCase() !== "lobby");
    }

    connection.on(
      "ParticipantJoined",
      (event: ParticipantJoinedEvent) => {
        handleLobbyEvent({
          type: "joined",
          participant: {
            participantId: event.id,
            name: event.name,
            avatarColor: event.avatarColor,
            role: event.role,
          },
        });
      }
    );

    const handleParticipantRemoved = (event: ParticipantRemovalEvent) => {
      if (event.participantId === currentParticipantId) {
        navigate("/", { replace: true });
        return;
      }

      handleLobbyEvent({
        type: "removed",
        participantId: event.participantId,
      });
    };

    const handleSessionStarted = () => {
      if (!isCurrent) return;

      setIsStarted(true);

      if (!isCreator) {
        navigate(`/sessions/${encodeURIComponent(sessionId)}/vote`, {
          replace: true,
        });
      }
    }

    connection.on("ParticipantLeft", handleParticipantRemoved);
    connection.on("ParticipantRemoved", handleParticipantRemoved);
    connection.on("SessionStarted", handleSessionStarted);

    connection.onclose((error) => {
      if (isCurrent && error) {
        setSessionError(
          "Соединение с лобби потеряно. Обновления участников временно недоступны."
        );
      }
    });

    connection.onreconnected(async () => {
      if (!isCurrent) return;

      isSyncingLobby = true;
      try {
        await connection.invoke("JoinSessionGroup", sessionId);
        await syncLobby();
        setSessionError(undefined);
      } catch (error) {
        if (isCurrent) {
          setSessionError(
            getApiErrorMessage(error) ??
            "Не удалось восстановить подключение к лобби."
          );
        }
      } finally {
        isSyncingLobby = false;
        if (isCurrent && queuedEvents.length > 0) {
          const pendingEvents = queuedEvents;
          queuedEvents = [];
          setParticipants((current) =>
            applyLobbyEvents(current, pendingEvents)
          );
        }
      }
    });

    async function connectToLobby() {
      isSyncingLobby = true;
      let isConnected = false;
      try {
        await connection.start();
        await connection.invoke("JoinSessionGroup", sessionId);
        isConnected = true;
      } catch (error) {
        if (isCurrent) {
          setSessionError(
            getApiErrorMessage(error) ??
            "Не удалось подключиться к обновлениям лобби."
          );
        }
        await connection.stop().catch((stopError: unknown) => {
          console.error("Не удалось закрыть соединение SignalR:", stopError);
        });
      }

      try {
        await syncLobby();
        if (isCurrent && isConnected) setSessionError(undefined);
      } catch (error) {
        if (isCurrent) {
          setSessionError(
            getApiErrorMessage(error) ?? "Не удалось загрузить лобби."
          );
        }
      } finally {
        isSyncingLobby = false;
        if (isCurrent && queuedEvents.length > 0) {
          const pendingEvents = queuedEvents;
          queuedEvents = [];
          setParticipants((current) =>
            applyLobbyEvents(current, pendingEvents)
          );
        }
      }
    }

    getSessionTasks(sessionId)
      .then((sessionTasks) => {
        if (isCurrent) setTasks(sessionTasks);
      })
      .catch((error: unknown) => {
        if (isCurrent) {
          setTasksError(
            getApiErrorMessage(error) ?? "Не удалось загрузить задачи."
          )
        }
      })
      .finally(() => {
        if (isCurrent) setTasksLoading(false);
      });

    void connectToLobby();

    return () => {
      isCurrent = false;
      void connection.stop().catch((error: unknown) => {
        console.error("Не удалось закрыть соединение SignalR:", error);
      });
    };
  }, [sessionId, useMockData, navigate, currentParticipantId, isCreator]);

  async function handleStartSession() {
    setIsStarting(true);
    setActionError(undefined);

    try {
      if (useMockData) {
        setIsStarted(true);
        return;
      }

      await startSession(sessionId);
      setIsStarted(true);
      navigate(`/sessions/${encodeURIComponent(sessionId)}/vote`);
    }
    catch (error) {
      setActionError(
        getApiErrorMessage(error) ?? "Не удалось запустить сессию."
      );
    }
    finally {
      setIsStarting(false);
    }
  }

  async function handleLeaveSession() {
    setIsLeaving(true);
    setActionError(undefined);

    if (useMockData) {
      navigate("/", { replace: true });
      return;
    }

    try {
      await leaveSession(sessionId);
      navigate("/", { replace: true });
    }
    catch (error) {
      setActionError(
        getApiErrorMessage(error) ?? "Не удалось покинуть сессию."
      );
      setIsLeaving(false);
    }
  }

  async function handleRemoveParticipant(participantId: string) {
    setRemovingParticipantId(participantId);
    setActionError(undefined);

    try {
      if (useMockData) {
        setParticipants((current) =>
          current.filter((participant) => participant.participantId !== participantId)
        );
        return;
      }

      await removeSessionParticipant(sessionId, participantId);
      setParticipants((current) =>
        current.filter((p) => p.participantId !== participantId)
      );
    }
    catch (error) {
      setActionError(
        getApiErrorMessage(error) ?? "Не удалось удалить участника из сессии."
      );
    }
    finally {
      setRemovingParticipantId(undefined);
    }
  }

  const ownerParticipantId = participants.find(
    (participant) => participant.role.toLocaleLowerCase() === "creator"
  )?.participantId;

  const youParticipantId = currentParticipantId ?? ownerParticipantId;
  const displayedParticipantCount =
    participants.length || sessionParticipantCount || 0;

  return {
    isCreator,
    participants,
    setIsCopied,
    isCopied,
    inviteDetails,
    tasks,
    tasksLoading,
    tasksError,
    sessionError,
    actionError,
    isStarting,
    isStarted,
    isLeaving,
    removingParticipantId,
    youParticipantId,
    displayedParticipantCount,
    handleStartSession,
    handleLeaveSession,
    handleRemoveParticipant,
  }
}