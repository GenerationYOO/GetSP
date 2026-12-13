import { api } from "../../../shared/api/api";
import type { SessionLobbyDto } from "../models/sessionLobby";
import type { SessionTaskDto } from "../models/sessionTask";

export async function getSessionLobby(sessionId: string): Promise<SessionLobbyDto> {
  const { data } = await api.get<SessionLobbyDto>(
    `/Sessions/${encodeURIComponent(sessionId)}/lobby`
  );
  return data;
}

export async function getSessionTasks(sessionId: string): Promise<SessionTaskDto[]> {
  const { data } = await api.get<SessionTaskDto[]>(
    `/Sessions/${encodeURIComponent(sessionId)}/tasks`
  );
  return data;
}

export async function startSession(sessionId: string): Promise<void> {
  await api.post(`/Sessions/${encodeURIComponent(sessionId)}/start`);
}

export async function removeSessionParticipant(
  sessionId: string,
  participantId: string
): Promise<void> {
  await api.delete(
    `/Sessions/${encodeURIComponent(sessionId)}/participants/${encodeURIComponent(participantId)}`
  );
}

export async function leaveSession(sessionId: string): Promise<void> {
  await api.post(`/Sessions/${encodeURIComponent(sessionId)}/leave`);
}
