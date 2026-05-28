import api from "./api";

export interface LoginRequest {
  email: string;
  password: string;
}

export const login = async (
  request: LoginRequest
) => {

  const response = await api.post(
    "/auth/login",
    request
  );

  return response.data;
};