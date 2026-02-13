import axios from "axios";
import { config } from "@/config/config";

export const api = axios.create({
  baseURL: config.apiBaseUrl,
  headers: { 
    "Content-Type": "application/json",
    "Accept": "application/json" 
  },
});

// Setup request interceptor to add Auth token automatically
api.interceptors.request.use(
  (config) => {
    const token = sessionStorage.getItem("portal_JWT");
    if (token) {
      config.headers.Authorization = `Bearer ${token}`;
    }
    return config;
  },
  (error) => Promise.reject(error)
);

// Setup response interceptor for error handling
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.response?.status === 401) {
      console.error("Unauthorized - token may be invalid or expired");
    }
    return Promise.reject(error);
  }
);