import { api } from "./useAxiosAuth";
import axios from "axios";

type ApiResponse<T> = {
  data: T;
  status: number;
};

export async function apiGet<T = unknown>(
  path: string
): Promise<ApiResponse<T>> {
  try {
    const response = await api.get<T>(path);
    return { data: response.data, status: response.status };
  } catch (error) {
    handleAxiosError(error);
  }
}

export async function apiPost<T = unknown>(
  path: string,
  data: unknown
): Promise<ApiResponse<T>> {
  try {
    const response = await api.post<T>(path, data);
    return { data: response.data, status: response.status };
  } catch (error) {
    handleAxiosError(error);
  }
}

export async function apiPut<T = unknown>(
  path: string,
  data: unknown
): Promise<ApiResponse<T>> {
  try {
    const response = await api.put<T>(path, data);
    return { data: response.data, status: response.status };
  } catch (error) {
    handleAxiosError(error);
  }
}

export async function apiPatch<T = unknown>(
  path: string,
  data?: unknown
): Promise<ApiResponse<T>> {
  try {
    const response = await api.patch<T>(path, data);
    return { data: response.data, status: response.status };
  } catch (error) {
    handleAxiosError(error);
  }
}

export async function apiDelete<T = unknown>(
  path: string
): Promise<ApiResponse<T>> {
  try {
    const response = await api.delete<T>(path);
    return { data: response.data, status: response.status };
  } catch (error) {
    handleAxiosError(error);
  }
}

function handleAxiosError(error: unknown): never {
  if (axios.isAxiosError(error)) throw error;
  throw new Error(`Unexpected error: ${(error as Error).message}`);
}