export interface LocationOperator {
  id: string;
  externalId: string;
  firstName: string;
  lastName: string;
  fullName: string;
  email: string;
  emailVerified: boolean;
  isActive: boolean;
  locationId: string | null;
  locationName: string | null;
  companyId: string | null;
  createdAt: string;
  updatedAt: string;
  lastLogin: string | null;
}

export interface CreateLocationOperatorDto {
  firstName: string;
  lastName: string;
  email: string;
  locationId: string;
}

export interface UpdateLocationOperatorDto {
  id: string;
  firstName?: string;
  lastName?: string;
  email?: string;
  locationId?: string;
  isActive?: boolean;
}
