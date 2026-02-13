import { Input } from "@/components/ui/input";
import { Button } from "@/components/ui/button";
import { Field, FieldGroup, FieldLabel, FieldSet } from "@/components/ui/field";

import { showErrorToast } from "@/services/toaster/toaster_functions";
import { showSuccessToast } from "@/services/toaster/toaster_functions";

import { EditCompanyFormNames } from "../../constants/edit_company_form_names";
import getEditCompanyFormData from "../../services/EditCompany/getEditCompanyFormData";
import companyUpdateHasHappened from "../../services/EditCompany/companyUpdateHasHappened";
import useUpdateCompany from "../../hooks/useUpdateCompany";

import type { CompanyInformationWithLocations } from "../../types";
import type { AxiosError } from "axios";

type EditCompanyFormProps = {
  companyInfo: CompanyInformationWithLocations;
  onOpenChange: (open: boolean) => void;
};

export default function EditCompanyForm({
  companyInfo,
  onOpenChange,
}: EditCompanyFormProps) {
  const { mutate, isPending } = useUpdateCompany();

  const currentCompanyData = {
    [EditCompanyFormNames.COMPANY_ID]: companyInfo.id,
    [EditCompanyFormNames.COMPANY_NAME]: companyInfo.name,
    [EditCompanyFormNames.COMPANY_CONTACT_EMAIL]: companyInfo.contactEmail,
  };

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const submissionData = getEditCompanyFormData(event);
    if (!companyUpdateHasHappened(currentCompanyData, submissionData)) {
      showErrorToast(
        "No changes detected. Please update the form before submitting."
      );
      return;
    }

    mutate(submissionData, {
      onSuccess: () => {
        showSuccessToast("Company details updated successfully.");
        onOpenChange(false);
      },
      onError: (err: unknown) => {
        const axiosError = err as AxiosError;
        showErrorToast(
          `${axiosError.response?.data}`,
          axiosError.response?.status
        );
      },
    });
  }

  return (
    <form onSubmit={handleSubmit}>
      <FieldGroup>
        <FieldSet>
          <input
            type="hidden"
            name={EditCompanyFormNames.COMPANY_ID}
            id={EditCompanyFormNames.COMPANY_ID}
            value={companyInfo.id}
          />
          <div className="grow gap-4 flex flex-col">
            <Field>
              <FieldLabel htmlFor={EditCompanyFormNames.COMPANY_NAME}>
                Company Name
              </FieldLabel>
              <Input
                id={EditCompanyFormNames.COMPANY_NAME}
                name={EditCompanyFormNames.COMPANY_NAME}
                placeholder="Enter the company name here"
                defaultValue={companyInfo.name}
                maxLength={70}
                required
              />
            </Field>
            <Field>
              <FieldLabel htmlFor={EditCompanyFormNames.COMPANY_CONTACT_EMAIL}>
                Contact Email
              </FieldLabel>
              <Input
                id={EditCompanyFormNames.COMPANY_CONTACT_EMAIL}
                name={EditCompanyFormNames.COMPANY_CONTACT_EMAIL}
                placeholder="Enter the contact email here"
                type="email"
                defaultValue={companyInfo.contactEmail}
                maxLength={100}
                required
              />
            </Field>
          </div>
        </FieldSet>
        <Button
          type="submit"
          disabled={isPending}
          className="w-1/3 xl:w-1/4 ml-auto"
        >
          {isPending ? "Updating..." : "Update Company Details"}
        </Button>
      </FieldGroup>
    </form>
  );
}
