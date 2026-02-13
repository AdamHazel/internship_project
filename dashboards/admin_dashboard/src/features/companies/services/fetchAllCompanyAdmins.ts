import type { CompanyAdminsByCompany } from "../types";
import { apiGet } from "@/services/api/api_functions";

export default function fetchAllCompanyAdmins(): Promise<CompanyAdminsByCompany> {
  return apiGet<CompanyAdminsByCompany>("/Companies/fetch-all-company-admins");
}
