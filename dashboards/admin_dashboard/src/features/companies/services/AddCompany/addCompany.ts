import { apiPost } from "@/services/api/api_functions";
import type { AddCompanyFormData } from "../../types";

export default function addCompany(
  newCompanyData: AddCompanyFormData
): Promise<void> {
  return apiPost<void>("/Companies/add-company", newCompanyData);
}
