import type { CompanyAdmin } from "@/types/companyAdmin";

// Re-export the type for convenience
export type { CompanyAdmin };

/*
 * Mock data for CompanyAdmins - for development only
 * TODO: Remove this file when real API is implemented
 * 
 * This represents CompanyAdmins across multiple companies
 * - NewbringerAdmin can see all of these
 * - CompanyAdmin can only see admins from their own company
 */
export const mockCompanyAdmins: CompanyAdmin[] = [
  {
    id: "ca-1",
    externalId: "auth0|ca123456",
    name: "Michael Anderson",
    email: "michael.a@arcadecompany.com",
    isActive: true,
    companyId: "00000000-0000-0000-0000-000000000001",
    companyName: "Arcade Company A/S",
    createdAt: "2024-01-15",
  },
  {
    id: "ca-2",
    externalId: "auth0|ca234567",
    name: "Lisa Martinez",
    email: "lisa.m@arcadecompany.com",
    isActive: true,
    companyId: "00000000-0000-0000-0000-000000000001",
    companyName: "Arcade Company A/S",
    createdAt: "2024-02-20",
  },
  {
    id: "ca-3",
    externalId: "auth0|ca345678",
    name: "David Chen",
    email: "david.c@funzone.no",
    isActive: true,
    companyId: "comp-2",
    companyName: "FunZone Norway",
    createdAt: "2024-03-10",
  },
  {
    id: "ca-4",
    externalId: "auth0|ca456789",
    name: "Sophie Hansen",
    email: "sophie.h@arcadecompany.com",
    isActive: false,
    companyId: "00000000-0000-0000-0000-000000000001",
    companyName: "Arcade Company A/S",
    createdAt: "2023-12-01",
  },
];
