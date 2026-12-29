import { api } from "../../../shared/api/api";
import type {
  RoundStatistics,
  SessionVoting, VoteValue, RoundVotes, RevoteRound
} from "../models/VotingModels";

export async function getSessionVoting(sessionId: string): Promise<SessionVoting> {
  const { data } = await api.get<SessionVoting>(
    `/sessions/${encodeURIComponent(sessionId)}/voting`
  );
  return data;
}

export async function getRoundStatistics(roundId: string): Promise<RoundStatistics> {
  const { data } = await api.get<RoundStatistics>(
    `/rounds/${encodeURIComponent(roundId)}/statistics`
  )
  return data;
}

export async function sendVote(roundId: string, vote: VoteValue): Promise<void> {
  await api.post<void>(
    `/rounds/${encodeURIComponent(roundId)}/votes`,
    vote
  );
}

export async function getRoundVotes(roundId: string): Promise<RoundVotes> {
  const { data } = await api.get<RoundVotes>(
    `/rounds/${encodeURIComponent(roundId)}/votes`
  );
  return data;
}

export async function revealRound(roundId: string): Promise<void> {
  await api.post(`/rounds/${encodeURIComponent(roundId)}/reveal`);
}

export async function revoteRound(taskId: string): Promise<RevoteRound> {
  const { data } = await api.post<RevoteRound>(
    `/tasks/${encodeURIComponent(taskId)}/rounds`
  );
  return data;
}

export async function goToNextTask(sessionId: string): Promise<void> {
  await api.post(`/sessions/${encodeURIComponent(sessionId)}/next-task`);
}

