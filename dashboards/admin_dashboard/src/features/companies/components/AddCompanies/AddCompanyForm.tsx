import { Input } from "@/components/ui/input";
import { Button } from "@/components/ui/button";
import { Field, FieldGroup, FieldLabel, FieldSet } from "@/components/ui/field";

import useAddCompanyForm from "../../hooks/useAddCompanyForm";
import useAddCompany from "../../hooks/useAddCompany";
import getAddCompanyFormData from "../../services/AddCompany/getAddCompanyFormData";

import { AddCompanyFormNames } from "../../constants/add_company_form_names";

import { showErrorToast } from "@/services/toaster/toaster_functions";
import { showSuccessToast } from "@/services/toaster/toaster_functions";

import type { AxiosError } from "axios";

type AddCompanyFormProps = {
  closeDialog: () => void;
};

export default function AddCompanyForm({ closeDialog }: AddCompanyFormProps) {
  const { mutate, isPending } = useAddCompany();
  const { formData, updateField, resetForm } = useAddCompanyForm();

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const submissionData = getAddCompanyFormData(event);

    mutate(submissionData, {
      onSuccess: () => {
        showSuccessToast("Company added successfully.");
        resetForm();
        closeDialog();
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

  function handleCancel(e: React.MouseEvent<HTMLButtonElement>) {
    e.preventDefault();
    resetForm();
    closeDialog();
  }

  return (
    <form onSubmit={handleSubmit}>
      <FieldGroup>
        <FieldSet>
          <div className="grow gap-4 flex flex-col">
            <Field>
              <FieldLabel htmlFor={AddCompanyFormNames.COMPANY_NAME}>
                Company Name
              </FieldLabel>
              <Input
                id={AddCompanyFormNames.COMPANY_NAME}
                name={AddCompanyFormNames.COMPANY_NAME}
                placeholder="Enter the company name here"
                value={formData[AddCompanyFormNames.COMPANY_NAME]}
                onChange={(e) =>
                  updateField(AddCompanyFormNames.COMPANY_NAME, e.target.value)
                }
                maxLength={70}
                required
              />
            </Field>
            <Field>
              <FieldLabel htmlFor={AddCompanyFormNames.COMPANY_CONTACT_EMAIL}>
                Contact Email
              </FieldLabel>
              <Input
                id={AddCompanyFormNames.COMPANY_CONTACT_EMAIL}
                name={AddCompanyFormNames.COMPANY_CONTACT_EMAIL}
                placeholder="Enter the contact email here"
                type="email"
                value={formData[AddCompanyFormNames.COMPANY_CONTACT_EMAIL]}
                onChange={(e) =>
                  updateField(
                    AddCompanyFormNames.COMPANY_CONTACT_EMAIL,
                    e.target.value
                  )
                }
                maxLength={100}
                required
              />
            </Field>
          </div>
        </FieldSet>
        <div className="flex flex-col md:flex-row gap-6 md:justify-end">
          <Button
            type="submit"
            disabled={isPending}
            className="w-1/3 xl:w-1/4 ml-auto"
          >
            {isPending ? "Adding..." : "Add Company"}
          </Button>
          <Button
            variant="outline"
            className="w-full md:w-1/3 xl:w-1/4"
            onClick={handleCancel}
          >
            Cancel
          </Button>
        </div>
      </FieldGroup>
    </form>
  );
}
