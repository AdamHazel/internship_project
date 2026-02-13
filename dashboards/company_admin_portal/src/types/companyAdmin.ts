export interface CompanyAdmin {
  id: string;
  externalId: string; // referance to Auth0 ID
  name: string;
  email: string;
  isActive: boolean;
  companyId: string;
  companyName: string;
  createdAt?: string;
}

export interface CreateCompanyAdminDto {
  name: string;
  email: string;
  companyId: string;
}

export interface UpdateCompanyAdminDto {
  id: string;
  name?: string;
  email?: string;
  isActive?: boolean;
}
