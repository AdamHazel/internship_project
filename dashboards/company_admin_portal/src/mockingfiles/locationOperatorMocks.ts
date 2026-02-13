import type { LocationOperator } from "@/types/locationOperator";

// Re-export the type for convenience
export type { LocationOperator };

/*
 * Mock data for LocationOperators - for development only
 * TODO: Remove this file when real API is implemented
 * 
 * LocationOperators work at specific arcade locations
 * - LocationAdmin can create and manage operators at their location(s)
 */
export const mockLocationOperators: LocationOperator[] = [
  {
    id: "lo-1",
    externalId: "auth0|op123456",
    firstName: "Sarah",
    lastName: "Johnson",
    fullName: "Sarah Johnson",
    email: "sarah.j@example.com",
    emailVerified: true,
    isActive: true,
    locationId: "00000000-0000-0000-0000-000000000010",
    locationName: "Downtown Arcade",
    companyId: "00000000-0000-0000-0000-000000000001",
    createdAt: new Date("2024-01-15").toISOString(),
    updatedAt: new Date("2024-01-15").toISOString(),
    lastLogin: new Date("2024-11-15").toISOString(),
  },
  {
    id: "lo-2",
    externalId: "auth0|op789012",
    firstName: "Mike",
    lastName: "Chen",
    fullName: "Mike Chen",
    email: "mike.c@example.com",
    emailVerified: true,
    isActive: true,
    locationId: "00000000-0000-0000-0000-000000000010",
    locationName: "Downtown Arcade",
    companyId: "00000000-0000-0000-0000-000000000001",
    createdAt: new Date("2024-02-10").toISOString(),
    updatedAt: new Date("2024-02-10").toISOString(),
    lastLogin: new Date("2024-11-18").toISOString(),
  },
  {
    id: "lo-3",
    externalId: "auth0|op345678",
    firstName: "Emma",
    lastName: "Wilson",
    fullName: "Emma Wilson",
    email: "emma.w@example.com",
    emailVerified: true,
    isActive: false,
    locationId: "00000000-0000-0000-0000-000000000010",
    locationName: "Downtown Arcade",
    companyId: "00000000-0000-0000-0000-000000000001",
    createdAt: new Date("2024-03-05").toISOString(),
    updatedAt: new Date("2024-10-20").toISOString(),
    lastLogin: new Date("2024-10-15").toISOString(),
  },
];
