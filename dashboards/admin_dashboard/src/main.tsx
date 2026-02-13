import { createRoot } from "react-dom/client";
import { BrowserRouter } from "react-router-dom";
import "./styles/index.css";
import App from "./App.tsx";

import { QueryClientProvider } from "@tanstack/react-query";
import { queryClient } from "./lib/queryClient.ts";
import { ReactQueryDevtools } from "@tanstack/react-query-devtools";
import { Auth0ProviderWithConfig } from "./auth/components/Auth0ProviderWithConfig.tsx";
import { AuthGate } from "./auth/components/AuthGate.tsx";

createRoot(document.getElementById("root")!).render(
  <BrowserRouter>
    <Auth0ProviderWithConfig>
      <AuthGate>
        <QueryClientProvider client={queryClient}>
          <App />
          <ReactQueryDevtools initialIsOpen={false} />
        </QueryClientProvider>
      </AuthGate>
    </Auth0ProviderWithConfig>
  </BrowserRouter>
);
