import { apiPost } from "@/services/api/api_functions";
import type { EditCompanyFormData } from "../../types";

export default function updateCompany(
  updatedCompanyData: EditCompanyFormData
): Promise<void> {
  return apiPost<void>("/Companies/update-company", updatedCompanyData);
}
