/*
 * Mock data for LocationAdmins - for development only
 * TODO: Remove this file when real API is implemented
 * 
 * This represents LocationAdmins within companies
 * - CompanyAdmin can create and view location admins in their company
 * - LocationAdmin can create other location admins for their location(s)
 */

export interface LocationAdmin {
  id: string;
  externalId: string; // Auth0 ID
  name: string;
  email: string;
  isActive: boolean;
  locationId: string | null;
  companyId: string | null;
  locationName?: string;
}

export const mockLocationAdmins: LocationAdmin[] = [
  {
    id: "la-1",
    externalId: "auth0|la123456",
    name: "John Doe",
    email: "john@example.com",
    isActive: true,
    locationId: "00000000-0000-0000-0000-000000000010",
    companyId: "00000000-0000-0000-0000-000000000001",
    locationName: "Downtown Arcade",
  },
  {
    id: "la-2",
    externalId: "auth0|la789012",
    name: "Jane Smith",
    email: "jane@example.com",
    isActive: true,
    locationId: "00000000-0000-0000-0000-000000000010",
    companyId: "00000000-0000-0000-0000-000000000001",
    locationName: "Downtown Arcade",
  },
  {
    id: "la-3",
    externalId: "auth0|la345678",
    name: "Erik Nordmann",
    email: "erik@example.com",
    isActive: true,
    locationId: "00000000-0000-0000-0000-000000000011",
    companyId: "00000000-0000-0000-0000-000000000001",
    locationName: "Westside Gaming",
  },
];
