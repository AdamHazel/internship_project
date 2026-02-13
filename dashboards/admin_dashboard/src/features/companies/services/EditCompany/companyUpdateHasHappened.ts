import type { EditCompanyFormData } from "../../types";
import { EditCompanyFormNames } from "../../constants/edit_company_form_names";

function companyUpdateHasHappened(
  initialCompanyData: EditCompanyFormData,
  updatedCompanyData: EditCompanyFormData
): boolean {
  if (
    initialCompanyData[EditCompanyFormNames.COMPANY_NAME] !==
    updatedCompanyData[EditCompanyFormNames.COMPANY_NAME]
  ) {
    return true;
  }
  if (
    initialCompanyData[EditCompanyFormNames.COMPANY_CONTACT_EMAIL] !==
    updatedCompanyData[EditCompanyFormNames.COMPANY_CONTACT_EMAIL]
  ) {
    return true;
  }
  return false;
}
export default companyUpdateHasHappened;
