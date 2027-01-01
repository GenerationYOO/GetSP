export type ImportFormErrors = {
  name?: string;
  file?: string;
  youTrackLink?: string;
  youTrackToken?: string;
};
export type ImportedTask = {
  externalId: string;
  title: string;
  project: string;
  tags: string[];
  reporter: string;
  createdAtSource: string;
  updatedAtSource: string;
  isCompleted: boolean;
  priority: number;
  type: string;
  state: string;
  assignee: string;
  originalEstimation: number | null;
  storyPoints: number | null;
  sprints: string;
  idealDays: number | null;
  description: string;
  votes: number;
  order: number;
}

export type ImportPreviewResponse = {
  importId: string;
  tasks: ImportedTask[];
  warnings: string[];
}

export type CreateSessionResponse = {
  sessionId: string,
  name: string,
  inviteCode: string,
  inviteLink: string,
  qrCodeBase64: string,
}

export type CreateSessionForm = {
  name: string;
  importId: string;
  tasks: ImportedTask[];
}

export type CreateGuestSessionRequest = {
  name: string;
  importId: string;
  tasks: ImportedTask[];
  guestName: string;
  avatarColor: string;
}

export type CreateGuestSessionResponse = {
  sessionId: string;
  name: string;
  inviteCode: string;
  inviteLink: string;
  qrCodeBase64: string;
  participantId: string;
  guestName: string;
  avatarColor: string;
  accessToken: string;
}