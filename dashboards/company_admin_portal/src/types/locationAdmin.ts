export interface LocationAdmin {
  id: string;
  externalId: string;
  firstName: string;
  lastName: string;
  fullName: string;
  email: string;
  emailVerified: boolean;
  isActive: boolean;
  locationId: string;
  locationName: string | null;
  companyId: string;
  createdAt: string;
  updatedAt: string;
  lastLogin: string | null;
}

export interface CreateLocationAdminDto {
  firstName: string;
  lastName: string;
  email: string;
  locationId?: string;
  companyId: string;
}

export interface UpdateLocationAdminDto {
  id: string;
  firstName?: string;
  lastName?: string;
  locationId?: string;
  isActive?: boolean;
}
