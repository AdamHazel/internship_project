import { Routes, Route, Navigate } from "react-router-dom";
import { AppSidebar } from "@/components/sidebar/app-sidebar";
import { SidebarInset, SidebarProvider } from "@/components/ui/sidebar";
import { Toaster } from "@/components/ui/sonner";
import { useAuth } from "@/context/AuthContext";
import { ProtectedRoute } from "@/components/routing/ProtectedRoute";
import { UserRole } from "@/types/auth";
import HomePage from "@/pages/HomePage";
import LoginPage from "@/pages/LoginPage";
import { LocationsPage } from "@/pages/LocationsPage";
import { LocationAdminsPage } from "@/pages/LocationAdminsPage";
import { LocationOperatorsPage } from "@/pages/LocationOperatorsPage";
import { CompanyAdminsPage } from "@/pages/CompanyAdminsPage";

/* ROLE-BASED ACCESS CONTROL:
 * All roles use Auth0 format: arcade:<RoleName>
 * - arcade:NewbringerAdmin: Full system access
 * - arcade:CompanyAdmin: Company-wide management
 * - arcade:LocationAdmin: Location-specific management
 * - arcade:LocationOperator: Operator access to arcade machines
 * - arcade:RegisteredUser: Regular user/player
 * 
 * Protected routes enforce role requirements via ProtectedRoute component
  └[ಠ_ಠ]┘ */
export default function App() {
  const { isAuthenticated } = useAuth();

  if (!isAuthenticated) {
    return <LoginPage />;
  }

  return (
    <SidebarProvider>
      <Toaster richColors position="top-center" />
      <AppSidebar />
      <SidebarInset>
        <div className="px-8 py-4">
          <Routes>
            <Route path="/" element={<HomePage />} />
            
            {/* Location Admins - CompanyAdmin and LocationAdmin can manage */}
            <Route 
              path="/location-admins" 
              element={
                <ProtectedRoute allowedRoles={[UserRole.CompanyAdmin, UserRole.LocationAdmin]}>
                  <LocationAdminsPage />
                </ProtectedRoute>
              } 
            />
            
            {/* Locations - CompanyAdmin and LocationAdmin can manage */}
            <Route 
              path="/locations" 
              element={
                <ProtectedRoute allowedRoles={[UserRole.CompanyAdmin, UserRole.LocationAdmin]}>
                  <LocationsPage />
                </ProtectedRoute>
              } 
            />
            
            {/* Location Operators - Only LocationAdmin can manage */}
            <Route 
              path="/location-operators" 
              element={
                <ProtectedRoute allowedRoles={[UserRole.LocationAdmin]}>
                  <LocationOperatorsPage />
                </ProtectedRoute>
              } 
            />
            
            {/* NewbringerAdmin and CompanyAdmin - manage company admins */}
            <Route 
              path="/company-admins" 
              element={
                <ProtectedRoute allowedRoles={[UserRole.NewbringerAdmin, UserRole.CompanyAdmin]}>
                  <CompanyAdminsPage />
                </ProtectedRoute>
              } 
            />
            
            {/* NewbringerAdmin only */}
            <Route 
              path="/companies" 
              element={
                <ProtectedRoute allowedRoles={[UserRole.NewbringerAdmin]}>
                  <div>Companies Page</div>
                </ProtectedRoute>
              } 
            />
            
            {/* ComapnyAdmin can manage games for their company */}
            <Route 
              path="/games" 
              element={
                <ProtectedRoute allowedRoles={[UserRole.CompanyAdmin]}>
                  <div>Games Page</div>
                </ProtectedRoute>
              } 
            />
            
            <Route 
              path="/games/price-plans" 
              element={
                <ProtectedRoute allowedRoles={[UserRole.CompanyAdmin]}>
                  <div>Price Plans Page</div>
                </ProtectedRoute>
              } 
            />
            
            <Route path="*" element={<Navigate to="/" replace />} />
          </Routes>
        </div>
      </SidebarInset>
    </SidebarProvider>
  );
}