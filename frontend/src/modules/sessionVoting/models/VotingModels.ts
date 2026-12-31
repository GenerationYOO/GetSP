export type Task = {
  id: string;
  externalId: string;
  title: string;
  description: string;
  priority?: number;
  tags?: string[];
  reporter?: string | null;
  assignee?: string | null;
  createdAtSource?: string | null;
  updatedAtSource?: string | null;
};

export type VoteValue =
  | { value: number; specialValue?: never }
  | {
      specialValue: "CannotEstimate" | "NeedBreak";
      value?: never;
    };

export type RoundStatus =
  | "Voting"
  | "RevealCountdown"
  | "Revealed"
  | "Completed";

export type SessionVotingParticipant = {
  id: string;
  name: string;
  avatarColor: string;
  role: string;
  hasAnswered: boolean;
  answer: VoteValue | null;
};

export type Round = {
  id: string;
  roundNumber: number;
  status: RoundStatus;
};

export type SessionVoting = {
  sessionId: string;
  currentTask: Task;
  participants: SessionVotingParticipant[];
  round: Round;
  answeredCount: number;
  participantsCount: number;
  myVote: VoteValue | null;
  myRole: "Creator" | "Guest";
  statistics: RoundStatistics | null;
  totalTasksCount: number;
  currentTaskNumber: number;
  upcomingTasks: Task[];
};

export type VoteDistribution = {
  value: number;
  count: number;
};

export type RoundStatistics = {
  roundId: string;
  mode: number[] | null;
  median: number | null;
  average: number | null;
  minValue: number | null;
  maxValue: number | null;
  range: number | null;
  numericVotesCount: number;
  cannotEstimateCount: number;
  needBreakCount: number;
  noAnswerCount: number;
  distribution: VoteDistribution[];
};

export type RoundVote = {
  participantId: string;
  participantName: string;
  value: number | null;
  specialValue: "CannotEstimate" | "NeedBreak" | null;
};

export type RoundVotes = {
  roundId: string;
  votes: RoundVote[];
};

export type RevoteRound = {
  id: string;
  taskId: string;
  roundNumber: number;
  status: RoundStatus;
  answeredCount: number;
};
