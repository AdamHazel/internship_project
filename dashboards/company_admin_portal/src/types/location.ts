export interface Location {
  id: string;
  name: string;
  address: string;
  city: string;
  postalCode: string;
  country: string;
  companyId: string;
  isActive: boolean;
  companyName?: string; // From backend
  adminCount?: number; // From backend
  operatorCount?: number; // From backend
  locationAdmins?: string[]; // For mock data compatibility
  operatorsCount?: number; // For mock data compatibility
}

export interface CreateLocationDto {
  name: string;
  address: string;
  city: string;
  postalCode: string;
  country: string;
  companyId: string;
}

export interface UpdateLocationDto {
  id: string;
  name?: string;
  address?: string;
  city?: string;
  postalCode?: string;
  country?: string;
  isActive?: boolean;
}
