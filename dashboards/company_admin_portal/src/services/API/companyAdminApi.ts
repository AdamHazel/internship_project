import { apiGet, apiPost, apiPut, apiDelete } from "./api";
import type {
  CompanyAdmin,
  CreateCompanyAdminDto,
  UpdateCompanyAdminDto,
} from "@/types/companyAdmin";

export const companyAdminService = {
  /*
   * Get all company admins
   * - NewbringerAdmin: gets all company admins across all companies
   * - CompanyAdmin: gets only admins from their own company
   * Endpoint: GET /company-admins
   */
  async getCompanyAdmins(): Promise<CompanyAdmin[]> {
    const response = await apiGet<CompanyAdmin[]>("/company-admins");
    return response.data;
  },

  /*
   * Get single company admin by ID
   * Endpoint: GET /company-admins/:id
   */
  async getCompanyAdminById(id: string): Promise<CompanyAdmin> {
    const response = await apiGet<CompanyAdmin>(`/company-admins/${id}`);
    return response.data;
  },

  /*
   * Create new company admin
   * - NewbringerAdmin: can create for any company (must specify companyId)
   * - CompanyAdmin: creates for their own company
   * Endpoint: POST /company-admins
   */
  async createCompanyAdmin(data: CreateCompanyAdminDto): Promise<CompanyAdmin> {
    const response = await apiPost<CompanyAdmin>("/company-admins", data);
    return response.data;
  },

  /*
   * Update company admin
   * Endpoint: PUT /company-admins/:id
   */
  async updateCompanyAdmin(data: UpdateCompanyAdminDto): Promise<CompanyAdmin> {
    const response = await apiPut<CompanyAdmin>(`/company-admins/${data.id}`, data);
    return response.data;
  },

  /*
   * Delete company admin
   * Endpoint: DELETE /company-admins/:id
   */
  async deleteCompanyAdmin(id: string): Promise<void> {
    await apiDelete<void>(`/company-admins/${id}`);
  },
};
