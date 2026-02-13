import { Navigate } from "react-router-dom";
import { useAuth } from "@/context/AuthContext";
import type { UserRole } from "@/types/auth";

interface ProtectedRouteProps {
  children: React.ReactNode;
  allowedRoles: UserRole[];
}

// Checks if user has the right role from Auth0 (arcade:<RoleName>)
// Shows "Access Denied" if they don't belong here
export function ProtectedRoute({ children, allowedRoles }: ProtectedRouteProps) {
  const { user, isAuthenticated } = useAuth();

  if (!isAuthenticated) {
    return <Navigate to="/login" replace />;
  }

  if (!user || !allowedRoles.includes(user.role)) {
    // User doesn't have permission - redirect to home or show error 403 (The server understood your request but refuses to authorize it, indicating a permission issue)
    return (
      <div className="flex items-center justify-center min-h-[400px]">
        <div className="text-center">
          <h1 className="text-3xl font-bold text-destructive">Access Denied</h1>
          <p className="text-muted-foreground mt-2">
            You don't have permission to access this page.
          </p>
          <p className="text-sm text-muted-foreground mt-1">
            Required role: {allowedRoles.join(", ")}
          </p>
        </div>
      </div>
    );
  }

  return <>{children}</>;
}
