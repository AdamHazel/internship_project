import type { CompanyInformationWithLocations } from "../types";
import { apiGet } from "@/services/api/api_functions";

export default function fetchAllCompanies(): Promise<
  CompanyInformationWithLocations[]
> {
  return apiGet("/companies/fetch-all-companies");
}
