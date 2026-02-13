/*
 * User roles matching Auth0 roles with arcade:<RoleName>
 * These roles control access to different endpoints of the application
 */
export const UserRole = {
  NewbringerAdmin: "arcade:NewbringerAdmin",
  CompanyAdmin: "arcade:CompanyAdmin",
  LocationAdmin: "arcade:LocationAdmin",
  LocationOperator: "arcade:LocationOperator",
  RegisteredUser: "arcade:RegisteredUser",
} as const;

export type UserRole = typeof UserRole[keyof typeof UserRole];

export interface User {
  id: string;
  name: string;
  email: string;
  role: UserRole;
  avatar?: string;
  companyId?: string;
  locationId?: string;
}

export interface AuthState {
  user: User | null;
  token: string | null;
  isAuthenticated: boolean;
}
