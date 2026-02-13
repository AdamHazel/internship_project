import type { Location as LocationType } from "@/types/location";

/*
 * Mock data for Locations - for development only
 * TODO: Remove this file when real API is implemented
 * 
 * Represents arcade locations within companies
 * - LocationAdmin can create and manage their locations
 * - CompanyAdmin can view all locations in their company
 */

export interface Location extends LocationType {
  locationAdmins: string[]; // Array of admin names
  operatorsCount: number;
}

// Mock data with REAL GUIDs that match database seed data
// Backend will automatically seed these on startup in development mode
export const mockLocations: Location[] = [
  {
    id: "00000000-0000-0000-0000-000000000010", // Matches backend seed
    name: "Downtown Arcade",
    address: "123 Main Street",
    city: "Oslo",
    postalCode: "0150",
    country: "Norway",
    isActive: true,
    locationAdmins: ["John Doe", "Jane Smith"],
    operatorsCount: 5,
    companyId: "00000000-0000-0000-0000-000000000001", // Matches backend seed
  },
  {
    id: "00000000-0000-0000-0000-000000000011", // Matches backend seed
    name: "Westside Gaming",
    address: "456 West Avenue",
    city: "Bergen",
    postalCode: "5003",
    country: "Norway",
    isActive: true,
    locationAdmins: ["Erik Nordmann"],
    operatorsCount: 3,
    companyId: "00000000-0000-0000-0000-000000000001", // Matches backend seed
  },
];
