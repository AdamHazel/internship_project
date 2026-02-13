import { apiDelete } from "@/services/api/api_functions";

export default function deleteCompanyAdmin(
  companyId: string,
  userId: string
): Promise<void> {
  return apiDelete<void>(
    `/CompanyAdmins/${companyId}/delete-company-admin?userId=${encodeURIComponent(
      userId
    )}`
  );
}
