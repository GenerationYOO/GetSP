let accessToken: string | null = null;
const guestTokenKey = (inviteCode: string) =>
  `getsp:guest-token:${inviteCode.toUpperCase()}`;

export function setAccessToken(token: string) {
  accessToken = token;
}

export function saveGuestToken(inviteCode: string, token: string) {
  sessionStorage.setItem(guestTokenKey(inviteCode), token);
  setAccessToken(token);
}

export function restoreGuestToken(inviteCode: string) {
  const token = sessionStorage.getItem(guestTokenKey(inviteCode));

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