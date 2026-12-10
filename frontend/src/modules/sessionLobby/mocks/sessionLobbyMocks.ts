import { AVATAR_COLORS } from "../../../shared/constants/avatarColors";
import type { SessionDetailsState } from "../models/sessionDetailsState";

export const MOCK_SESSION_DETAILS_STATE: SessionDetailsState = {
  kind: "created",
  session: {
    sessionId: "mock-session-12",
    name: "Planning Poker — Sprint 12",
    inviteCode: "W5CKBRUT",
    inviteLink: "http://localhost:5173/join/W5CKBRUT",
    qrCodeBase64: "213",
  },
};

export const MOCK_SESSION_PARTICIPANTS = [
  {
    name: "Иван Иванов",
    color: AVATAR_COLORS[0],
    isCreator: true,
    isYou: true,
  },
  {
    name: "Мария Волкова",
    color: AVATAR_COLORS[1],
    isCreator: false,
    isYou: false,
  },
  {
    name: "Алексей Смирнов",
    color: AVATAR_COLORS[2],
    isCreator: false,
    isYou: false,
  },
  {
    name: "Анна Петрова",
    color: AVATAR_COLORS[3],
    isCreator: false,
    isYou: false,
  },
];
