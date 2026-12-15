export type SessionLobbyDto = {
  sessionId: string;
  sessionName: string;
  joinCode: string;
  inviteLink: string;
  qrCodeBase64: string;
  status: string;
  participantsCount: number;
  participants: SessionLobbyParticipantDto[];
};

export type SessionLobbyParticipantDto = {
  id: string;
  name: string;
  avatarColor: string;
  role: string;
  connectionStatus: string;
  joinedAt: string;
};
