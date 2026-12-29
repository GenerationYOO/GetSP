import type { RoundStatus } from "./VotingModels";

export type VoteEvent = {
  roundId: string;
  participantId: string;
  answeredCount: number;
  participantsCount: number;
  hasAnswered: boolean;
}

export type RoundUpdatedEvent = {
  roundId: string;
  status: RoundStatus;
}

export type RevealCountdownStartedEvent = {
  roundId: string;
  countdownSeconds: number;
  revealAt: string;
}

export type CardsRevealedEvent = {
  roundId: string;
  status: "Revealed";
}

export type StatisticsUpdatedEvent = {
  roundId: string;
}

export type NewRoundStartedEvent = {
  roundId: string;
  roundNumber: number;
  status: RoundStatus;
  answeredCount: number;
  participantsCount: number;
};

export type CurrentTaskChangedEvent = {
  taskId: string;
};

export type ParticipantConnectionEvent = {
  participantId: string;
};