import { apiGet, apiPost, apiPut, apiDelete } from "./api";
import type {
  LocationOperator,
  CreateLocationOperatorDto,
  UpdateLocationOperatorDto,
} from "@/types/locationOperator";

export const locationOperatorService = {
  /*
   * Get all location operators for current location
   * Endpoint: GET /location-operators
   */
  async getLocationOperators(): Promise<LocationOperator[]> {
    const response = await apiGet<LocationOperator[]>("/location-operators");
    return response.data;
  },

  /*
   * Get single location operator by ID
   * Endpoint: GET /location-operators/:id
   */
  async getLocationOperatorById(id: string): Promise<LocationOperator> {
    const response = await apiGet<LocationOperator>(`/location-operators/${id}`);
    return response.data;
  },

  /*
   * Create new location operator
   * Endpoint: POST /location-operators
   */
  async createLocationOperator(data: CreateLocationOperatorDto): Promise<LocationOperator> {
    const response = await apiPost<LocationOperator>("/location-operators", data);
    return response.data;
  },

  /*
   * Update location operator
   * Endpoint: PUT /location-operators/:id
   */
  async updateLocationOperator(data: UpdateLocationOperatorDto): Promise<LocationOperator> {
    const response = await apiPut<LocationOperator>(`/location-operators/${data.id}`, data);
    return response.data;
  },

  /*
   * Delete location operator
   * Endpoint: DELETE /location-operators/:id
   */
  async deleteLocationOperator(id: string): Promise<void> {
    await apiDelete<void>(`/location-operators/${id}`);
  },
};
