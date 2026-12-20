import type { CreateSessionResponse } from "../../createSession";
import type { SessionDTO } from "../../joinSession/models/joinSessionForm";

export type SessionDetailsState =
  | {
      kind: "created";
      session: CreateSessionResponse;
      participantId?: string;
    }
  | {
      kind: "joined";
      session: SessionDTO;
      participantName: string;
      inviteCode: string;
      participantId: string;
      role?: string;
    };
