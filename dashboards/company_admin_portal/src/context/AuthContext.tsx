import { createContext, useContext, useState, type ReactNode } from "react";
import type { User, AuthState } from "@/types/auth";
import { UserRole } from "@/types/auth";

interface AuthContextType extends AuthState {
  login: (user: User, token: string) => void;
  logout: () => void;
  hasRole: (role: UserRole) => boolean;
  hasAnyRole: (roles: UserRole[]) => boolean;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [authState, setAuthState] = useState<AuthState>(() => {
    // Try to restore from sessionStorage
    const token = sessionStorage.getItem("portal_JWT");
    const userStr = sessionStorage.getItem("portal_user");
    
    if (token && userStr) {
      try {
        const user = JSON.parse(userStr) as User;
        return { user, token, isAuthenticated: true };
      } catch {
        return { user: null, token: null, isAuthenticated: false };
      }
    }
    
    return { user: null, token: null, isAuthenticated: false };
  });

  const login = (user: User, token: string) => {
    sessionStorage.setItem("portal_JWT", token);
    sessionStorage.setItem("portal_user", JSON.stringify(user));
    setAuthState({ user, token, isAuthenticated: true });
  };

  const logout = () => {
    sessionStorage.removeItem("portal_JWT");
    sessionStorage.removeItem("portal_user");
    setAuthState({ user: null, token: null, isAuthenticated: false });
  };

  const hasRole = (role: UserRole): boolean => {
    return authState.user?.role === role;
  };

  const hasAnyRole = (roles: UserRole[]): boolean => {
    return authState.user ? roles.includes(authState.user.role) : false;
  };

  return (
    <AuthContext.Provider
      value={{
        ...authState,
        login,
        logout,
        hasRole,
        hasAnyRole,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error("useAuth must be used within AuthProvider");
  }
  return context;
}
