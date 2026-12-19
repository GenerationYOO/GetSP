import { AVATAR_COLORS } from "../../../shared/constants/avatarColors";
import { MOCK_TASK_PREVIEW } from "../../createSession/models/mockTaskPreview";
import type { SessionParticipantDTO } from "../../joinSession/models/joinSessionForm";
import type { SessionDetailsState } from "../models/sessionDetailsState";
import type { SessionTaskDto } from "../models/sessionTask";

export const MOCK_SESSION_DETAILS_STATE: SessionDetailsState = {
  kind: "created",
  participantId: "mock-participant-1",
  session: {
    sessionId: "mock-session-12",
    name: "Planning Poker — Sprint 12",
    inviteCode: "W5CKBRUT",
    inviteLink: "http://localhost:5173/join/W5CKBRUT",
    qrCodeBase64: "",
  },
};

export const MOCK_SESSION_PARTICIPANTS: SessionParticipantDTO[] = [
  {
    participantId: "mock-participant-1",
    name: "Иван Иванов",
    avatarColor: AVATAR_COLORS[0],
    role: "Creator",
    isGuest: false,
  },
  {
    participantId: "mock-participant-2",
    name: "Мария Волкова",
    avatarColor: AVATAR_COLORS[1],
    role: "Participant",
    isGuest: false,
  },
  {
    participantId: "mock-participant-3",
    name: "Алексей Смирнов",
    avatarColor: AVATAR_COLORS[2],
    role: "Participant",
    isGuest: false,
  },
  {
    participantId: "mock-participant-4",
    name: "Анна Петрова",
    avatarColor: AVATAR_COLORS[3],
    role: "Participant",
    isGuest: true,
  },
];

export const MOCK_SESSION_TASKS: SessionTaskDto[] =
  MOCK_TASK_PREVIEW.tasks.map((task, index) => ({
    id: `mock-task-${index + 1}`,
    ...task,
    originalEstimation: task.originalEstimation?.toString() ?? null,
    idealDays: task.idealDays?.toString() ?? null,
  }));
