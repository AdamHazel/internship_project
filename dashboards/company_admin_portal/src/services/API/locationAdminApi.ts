import { apiGet, apiPost, apiPut, apiDelete } from "./api";
import type { LocationAdmin } from "@/mockingfiles/locationAdminMocks";

// DTOs for creating and updating location admins
export interface CreateLocationAdminDto {
  name: string;
  email: string;
  locationId?: string;
  companyId?: string;
}

export interface UpdateLocationAdminDto {
  id: string;
  name?: string;
  email?: string;
  isActive?: boolean;
  locationId?: string;
}

export const locationAdminService = {
  /*
   * Get all location admins
   * - CompanyAdmin: gets location admins from their company
   * - LocationAdmin: gets admins from their location(s)
   * Endpoint: GET /location-admins
   */
  async getLocationAdmins(): Promise<LocationAdmin[]> {
    const response = await apiGet<LocationAdmin[]>("/location-admins");
    return response.data;
  },

  /*
   * Get single location admin by ID
   * Endpoint: GET /location-admins/:id
   */
  async getLocationAdminById(id: string): Promise<LocationAdmin> {
    const response = await apiGet<LocationAdmin>(`/location-admins/${id}`);
    return response.data;
  },

  /*
   * Create new location admin
   * - CompanyAdmin: creates admin for any location in their company
   * - LocationAdmin: creates admin for their specific location(s)
   * Endpoint: POST /location-admins
   */
  async createLocationAdmin(data: CreateLocationAdminDto): Promise<LocationAdmin> {
    const response = await apiPost<LocationAdmin>("/location-admins", data);
    return response.data;
  },

  /*
   * Update location admin
   * Endpoint: PUT /location-admins/:id
   */
  async updateLocationAdmin(data: UpdateLocationAdminDto): Promise<LocationAdmin> {
    const response = await apiPut<LocationAdmin>(`/location-admins/${data.id}`, data);
    return response.data;
  },

  /*
   * Delete location admin
   * Endpoint: DELETE /location-admins/:id
   */
  async deleteLocationAdmin(id: string): Promise<void> {
    await apiDelete<void>(`/location-admins/${id}`);
  },
};
