import { api } from "../../../shared/api/api";
import type { CreateSessionForm, CreateSessionResponse,
  CreateGuestSessionRequest, CreateGuestSessionResponse
 } from "../models/createSessionForm";


export async function createSession(
  form: CreateSessionForm): Promise<CreateSessionResponse> {
  const { data } = await api.post<CreateSessionResponse>("/Sessions", form);

  return data;
}

export async function createSessionGuest(
  form: CreateGuestSessionRequest): Promise<CreateGuestSessionResponse> {
  const { data } = await api.post<CreateGuestSessionResponse>(
    "/Sessions/guest", form);
  return data;
}