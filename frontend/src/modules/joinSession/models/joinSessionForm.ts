export type JoinSessionResponse = {
  participantId: string;
  guestName: string;
  sessionId: string;
  accessToken: string;
}

export type SessionDTO = {
  id: string;
  name: string;
  ownerName: string;
  status: string;
  participantCount: number;
  participants: SessionParticipantDTO[];
}

export type SessionParticipantDTO = {
  participantId: string;
  name: string;
  avatarColor: string;
  role: string;
  isGuest: boolean;
}

export type JoinSessionUserResponse = {
  participantId: string;
  sessionId: string;
  username: string;
  avatarColor: string;
  role: string;
}

export type JoinSessionFormError = {
  sessionId: string;
  guestName: string;
};