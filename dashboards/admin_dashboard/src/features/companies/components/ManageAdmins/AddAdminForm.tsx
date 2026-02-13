import { Input } from "@/components/ui/input";
import { Button } from "@/components/ui/button";
import {
  Field,
  FieldGroup,
  FieldLabel,
  FieldSet,
  FieldDescription,
} from "@/components/ui/field";

import { AddAdminFormNames } from "../../constants/add_admin_form_names";
import getAddAdminFormData from "../../services/AddAdmin/getAddAdminFormData";
import useAddCompanyAdmin from "../../hooks/useAddCompanyAdmin";

import { showErrorToast } from "@/services/toaster/toaster_functions";
import { showSuccessToast } from "@/services/toaster/toaster_functions";

import type { AxiosError } from "axios";

type AddAdminFormProps = {
  companyId: string;
};

export default function AddAdminForm({ companyId }: AddAdminFormProps) {
  const { mutate, isPending } = useAddCompanyAdmin();

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const submissionData = getAddAdminFormData(event);

    mutate(submissionData, {
      onSuccess: () => {
        showSuccessToast("Admin added successfully.");
        form.reset();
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
            name={AddAdminFormNames.COMPANY_ID}
            id={AddAdminFormNames.COMPANY_ID}
            value={companyId}
          />
          <div className="grow gap-4 flex flex-col">
            <Field>
              <FieldLabel htmlFor={AddAdminFormNames.ADMIN_NAME}>
                Name of admin
              </FieldLabel>
              <Input
                id={AddAdminFormNames.ADMIN_NAME}
                name={AddAdminFormNames.ADMIN_NAME}
                placeholder="Name of admin"
                maxLength={100}
                required
              />
              <FieldDescription className="text-xs">
                If user already exists, the existing name will be used rather
                than the name provided in the form.
              </FieldDescription>
            </Field>
            <Field>
              <FieldLabel htmlFor={AddAdminFormNames.ADMIN_EMAIL}>
                Email address
              </FieldLabel>
              <Input
                id={AddAdminFormNames.ADMIN_EMAIL}
                name={AddAdminFormNames.ADMIN_EMAIL}
                placeholder="Email address"
                maxLength={100}
                type="email"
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
          {isPending ? "Adding Admin..." : "Add Admin"}
        </Button>
      </FieldGroup>
    </form>
  );
}
