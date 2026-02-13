import { useEffect } from "react";

import { AppSidebar } from "@/components/sidebar/app-sidebar";
import { SidebarInset, SidebarProvider } from "@/components/ui/sidebar";
import { Toaster } from "@/components/ui/sonner";
import { useAuth0 } from "@auth0/auth0-react";
import { attachAuth0ToAxios } from "./auth/services/attachAuth0ToAxios";
import { apiClient } from "@/lib/axiosClient";
import MainContent from "@/features/routes/MainContent";

export default function App() {
  const auth = useAuth0();
  useEffect(() => {
    attachAuth0ToAxios(apiClient, auth);
  }, [auth]);

  return (
    <SidebarProvider>
      <Toaster richColors position="top-center" closeButton />
      <AppSidebar />
      <SidebarInset>
        <div className="px-8 py-4">
          <MainContent />
        </div>
      </SidebarInset>
    </SidebarProvider>
  );
}
