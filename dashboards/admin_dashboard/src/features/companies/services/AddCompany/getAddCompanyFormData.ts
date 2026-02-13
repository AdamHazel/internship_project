import { AddCompanyFormNames } from "../../constants/add_company_form_names";
import type { AddCompanyFormData } from "../../types";

function getAddCompanyFormData(
  form: React.FormEvent<HTMLFormElement>
): AddCompanyFormData {
  const formData = new FormData(form.currentTarget);

  return {
    [AddCompanyFormNames.COMPANY_NAME]: formData.get(
      AddCompanyFormNames.COMPANY_NAME
    ) as string,
    [AddCompanyFormNames.COMPANY_CONTACT_EMAIL]: formData.get(
      AddCompanyFormNames.COMPANY_CONTACT_EMAIL
    ) as string,
  };
}
export default getAddCompanyFormData;
