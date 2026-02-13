export type AppConfig = {
  apiBaseUrl: string;
};

const apiBaseUrl =
  import.meta.env.VITE_API_BASE_URL ?? "http://localhost:5047/api";

export const config: AppConfig = {
  apiBaseUrl,
};
