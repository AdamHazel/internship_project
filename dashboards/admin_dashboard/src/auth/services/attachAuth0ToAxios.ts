import type { AxiosInstance } from "axios";
import type { Auth0ContextInterface } from "@auth0/auth0-react";

export function attachAuth0ToAxios(
  client: AxiosInstance,
  auth: Auth0ContextInterface
) {
  client.interceptors.request.use(async (config) => {
    const token = await auth.getAccessTokenSilently();

    config.headers?.set("Authorization", `Bearer ${token}`);

    return config;
  });
}
