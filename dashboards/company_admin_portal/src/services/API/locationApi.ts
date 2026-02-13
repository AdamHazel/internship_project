import { apiGet, apiPost, apiPut, apiDelete } from "./api";
import type { Location } from "@/mockingfiles/locationMocks";

// DTOs for creating and updating locations
export interface CreateLocationDto {
  name: string;
  address: string;
  city: string;
  postalCode: string;
  country: string;
  companyId: string;
  locationAdminIds: string[]; // REQUIRED: At least 1 admin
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

export const locationService = {
  /*
   * Get all locations
   * - CompanyAdmin: gets all locations in their company
   * - LocationAdmin: gets their own locations
   * Endpoint: GET /locations
   */
  async getLocations(): Promise<Location[]> {
    const response = await apiGet<Location[]>("/locations");
    return response.data;
  },

  /*
   * Get single location by ID
   * Endpoint: GET /locations/:id
   */
  async getLocationById(id: string): Promise<Location> {
    const response = await apiGet<Location>(`/locations/${id}`);
    return response.data;
  },

  /*
   * Create new location
   * - LocationAdmin: creates location and is automatically assigned as admin
   * Endpoint: POST /locations
   */
  async createLocation(data: CreateLocationDto): Promise<Location> {
    const response = await apiPost<Location>("/locations", data);
    return response.data;
  },

  /*
   * Update location
   * Endpoint: PUT /locations/:id
   */
  async updateLocation(data: UpdateLocationDto): Promise<Location> {
    const response = await apiPut<Location>(`/locations/${data.id}`, data);
    return response.data;
  },

  /*
   * Delete location
   * Endpoint: DELETE /locations/:id
   */
  async deleteLocation(id: string): Promise<void> {
    await apiDelete<void>(`/locations/${id}`);
  },
};
