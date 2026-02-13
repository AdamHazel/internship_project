import { apiDelete } from "@/services/api/api_functions";

export default function deleteCompany(companyId: string): Promise<void> {
  return apiDelete<void>(`/Companies/delete-company/${companyId}`);
}
