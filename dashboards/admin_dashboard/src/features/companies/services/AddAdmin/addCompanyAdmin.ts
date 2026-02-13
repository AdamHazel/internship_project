import { apiPost } from "@/services/api/api_functions";
import type { AddAdminFormData } from "../../types";

export default function addCompanyAdmin(
  newAdminData: AddAdminFormData
): Promise<void> {
  return apiPost<void>("/CompanyAdmins/add-company-admin", newAdminData);
}
