let accessToken: string | null = null;
const guestTokenKey = (inviteCode: string) =>
  `getsp:guest-token:${inviteCode.toUpperCase()}`;
const guestSessionTokenKey = (sessionId: string) =>
  `getsp:guest-session-token:${sessionId}`;

export function setAccessToken(token: string) {
  accessToken = token;
}

export function saveGuestToken(inviteCode: string, token: string, sessionId?: string) {
  sessionStorage.setItem(guestTokenKey(inviteCode), token);

  if (sessionId) {
    sessionStorage.setItem(guestSessionTokenKey(sessionId), token);
  }

  setAccessToken(token);
}

export function restoreGuestToken(inviteCode: string) {
  const token = sessionStorage.getItem(guestTokenKey(inviteCode));

  if (token) {
    setAccessToken(token);
  }

  return token;
}

export function restoreGuestSessionToken(sessionId: string) {
  const token = sessionStorage.getItem(guestSessionTokenKey(sessionId));

  if (token) {
    setAccessToken(token);
  }

  return token;
}

export function getAccessToken(): string | null {
  return accessToken;
}

export function clearAccessToken() {
  accessToken = null;
}