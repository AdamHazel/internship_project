import { EditCompanyFormNames } from "@/features/companies/constants/edit_company_form_names";
import type { EditCompanyFormData } from "@/features/companies/types";

function getEditCompanyFormData(
  form: React.FormEvent<HTMLFormElement>
): EditCompanyFormData {
  const formData = new FormData(form.currentTarget);
  return {
    [EditCompanyFormNames.COMPANY_ID]: formData.get(
      EditCompanyFormNames.COMPANY_ID
    ) as string,
    [EditCompanyFormNames.COMPANY_NAME]: formData.get(
      EditCompanyFormNames.COMPANY_NAME
    ) as string,
    [EditCompanyFormNames.COMPANY_CONTACT_EMAIL]: formData.get(
      EditCompanyFormNames.COMPANY_CONTACT_EMAIL
    ) as string,
  };
}
export default getEditCompanyFormData;
