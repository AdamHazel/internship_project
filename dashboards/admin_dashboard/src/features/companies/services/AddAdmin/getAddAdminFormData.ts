import { AddAdminFormNames } from "../../constants/add_admin_form_names";
import type { AddAdminFormData } from "../../types";

function getAddAdminFormData(
  form: React.FormEvent<HTMLFormElement>
): AddAdminFormData {
  const formData = new FormData(form.currentTarget);
  return {
    [AddAdminFormNames.COMPANY_ID]: formData.get(
      AddAdminFormNames.COMPANY_ID
    ) as string,
    [AddAdminFormNames.ADMIN_NAME]: formData.get(
      AddAdminFormNames.ADMIN_NAME
    ) as string,
    [AddAdminFormNames.ADMIN_EMAIL]: formData.get(
      AddAdminFormNames.ADMIN_EMAIL
    ) as string,
  };
}

export default getAddAdminFormData;
