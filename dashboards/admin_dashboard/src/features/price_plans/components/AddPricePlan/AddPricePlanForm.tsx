import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { Button } from "@/components/ui/button";
import {
  Field,
  FieldDescription,
  FieldGroup,
  FieldLabel,
  FieldSet,
} from "@/components/ui/field";
import { AddPricePlanFormNames } from "@/features/price_plans/constants/add_price_plan_form_names";
import useAddPricePlan from "../../hooks/useAddPricePlan";
import getAddFormData from "../../services/AddPricePlans/getAddFormData";
import {
  showErrorToast,
  showSuccessToast,
} from "@/services/toaster/toaster_functions";
import usePricePlanForm from "../../hooks/usePricePlanForm";
import type { AxiosError } from "axios";
import type React from "react";

type AddPricePlanFormProps = {
  closeDialog: () => void;
};

export default function AddPricePlanForm({
  closeDialog,
}: AddPricePlanFormProps) {
  const { mutate, isPending } = useAddPricePlan();
  const { formData, updateField, resetForm } = usePricePlanForm();

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const submissionData = getAddFormData(event);

    mutate(submissionData, {
      onSuccess: () => {
        showSuccessToast("Price plan added successfully.");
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
          <FieldDescription>
            Add a new price plan by filling out the form below.
          </FieldDescription>
          <FieldGroup className="flex flex-col xl:flex-row gap-4">
            <Field className="flex-3">
              <FieldLabel htmlFor={AddPricePlanFormNames.PLAN_NAME}>
                Name of price plan
              </FieldLabel>
              <Input
                placeholder="Add name of price plan here (max 50 characters)"
                maxLength={50}
                id={AddPricePlanFormNames.PLAN_NAME}
                name={AddPricePlanFormNames.PLAN_NAME}
                value={formData.planName}
                onChange={(e) => updateField("planName", e.target.value)}
                required
              />
            </Field>
            <FieldGroup className="flex-1">
              <div className="flex gap-4">
                <Field>
                  <FieldLabel htmlFor={AddPricePlanFormNames.PLAN_PRICE_KR}>
                    Price (kr)
                  </FieldLabel>
                  <Input
                    type="number"
                    min={0}
                    id={AddPricePlanFormNames.PLAN_PRICE_KR}
                    name={AddPricePlanFormNames.PLAN_PRICE_KR}
                    value={formData.priceKr}
                    onChange={(e) =>
                      updateField("priceKr", Number(e.target.value))
                    }
                    required
                  />
                </Field>
                <Field>
                  <FieldLabel htmlFor={AddPricePlanFormNames.PLAN_PRICE_ORE}>
                    Price (Øre)
                  </FieldLabel>
                  <Input
                    type="number"
                    min={0}
                    max={99}
                    id={AddPricePlanFormNames.PLAN_PRICE_ORE}
                    name={AddPricePlanFormNames.PLAN_PRICE_ORE}
                    value={formData.priceOre}
                    onChange={(e) =>
                      updateField("priceOre", Number(e.target.value))
                    }
                    required
                  />
                </Field>
              </div>
            </FieldGroup>
          </FieldGroup>
          <Field>
            <FieldLabel htmlFor={AddPricePlanFormNames.PLAN_DESCRIPTION}>
              Price plan description
            </FieldLabel>
            <Textarea
              id={AddPricePlanFormNames.PLAN_DESCRIPTION}
              name={AddPricePlanFormNames.PLAN_DESCRIPTION}
              placeholder="Add description of price plan here (max 300 characters)"
              maxLength={300}
              value={formData.description}
              onChange={(e) => updateField("description", e.target.value)}
              required
            />
          </Field>
        </FieldSet>
        <div className="flex flex-col md:flex-row gap-6 md:justify-end">
          <Button
            type="submit"
            disabled={isPending}
            className="w-full md:w-1/3 xl:w-1/4"
          >
            {isPending ? "Adding..." : "Submit"}
          </Button>
          <Button
            variant="outline"
            disabled={isPending}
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
