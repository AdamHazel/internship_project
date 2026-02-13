import { Input } from "@/components/ui/input";
import { Textarea } from "@/components/ui/textarea";
import { Button } from "@/components/ui/button";
import { Field, FieldGroup, FieldLabel, FieldSet } from "@/components/ui/field";
import oreToKroneAndOre from "@/features/price_plans/services/oreToKroneAndOre";
import pricePlanUpdateHappenedCheck from "../../services/EditPricePlans/pricePlanUpdateHappenedCheck";
import { showErrorToast } from "@/services/toaster/toaster_functions";
import { showSuccessToast } from "@/services/toaster/toaster_functions";
import useUpdatePricePlan from "../../hooks/useUpdatePricePlan";
import getEditFormData from "../../services/EditPricePlans/getEditFormData";
import { EditPricePlanFormNames } from "@/features/price_plans/constants/edit_price_plan_form_names";
import type { SimplePricePlanInformation } from "../../types";
import type { EditPricePlanFormData } from "../../types";
import type { AxiosError } from "axios";

type EditPricePlanFormProps = {
  plan: SimplePricePlanInformation;
  closeDialog: () => void;
};

export default function EditPricePlanForm({
  plan,
  closeDialog,
}: EditPricePlanFormProps) {
  const { mutate, isPending } = useUpdatePricePlan();
  const { krone, ore } = oreToKroneAndOre(plan.priceOre);
  const currentPlanData: EditPricePlanFormData = {
    id: plan.id,
    name: plan.pricePlanName,
    priceKr: krone,
    priceOre: ore,
    description: plan.pricePlanDescription,
  };

  async function handleSubmit(event: React.FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const submissionData = getEditFormData(event);
    if (
      !pricePlanUpdateHappenedCheck(currentPlanData, submissionData) &&
      !isPending
    ) {
      showErrorToast(
        "No changes detected. Please update the form before submitting."
      );
      return;
    }

    mutate(submissionData, {
      onSuccess: () => {
        showSuccessToast("Price plan updated successfully.");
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

  return (
    <form onSubmit={handleSubmit}>
      <FieldGroup>
        <FieldSet>
          <input
            type="hidden"
            name={EditPricePlanFormNames.PRICE_PLAN_ID}
            id={EditPricePlanFormNames.PRICE_PLAN_ID}
            value={plan.id}
          />
          <FieldGroup className="flex flex-col xl:flex-row gap-4">
            <Field className="flex-2">
              <FieldLabel htmlFor={EditPricePlanFormNames.PRICE_PLAN_NAME}>
                Name of price plan
              </FieldLabel>
              <Input
                id={EditPricePlanFormNames.PRICE_PLAN_NAME}
                name={EditPricePlanFormNames.PRICE_PLAN_NAME}
                defaultValue={plan.pricePlanName}
                maxLength={50}
                required
              />
            </Field>
            <FieldGroup className="flex-1">
              <div className="flex gap-4">
                <Field>
                  <FieldLabel
                    htmlFor={EditPricePlanFormNames.PRICE_PLAN_PRICE_KR}
                  >
                    Price (kr)
                  </FieldLabel>
                  <Input
                    type="number"
                    min={0}
                    id={EditPricePlanFormNames.PRICE_PLAN_PRICE_KR}
                    name={EditPricePlanFormNames.PRICE_PLAN_PRICE_KR}
                    defaultValue={krone}
                  />
                </Field>
                <Field>
                  <FieldLabel
                    htmlFor={EditPricePlanFormNames.PRICE_PLAN_PRICE_ORE}
                  >
                    Price (Øre)
                  </FieldLabel>
                  <Input
                    type="number"
                    min={0}
                    max={99}
                    id={EditPricePlanFormNames.PRICE_PLAN_PRICE_ORE}
                    name={EditPricePlanFormNames.PRICE_PLAN_PRICE_ORE}
                    defaultValue={ore}
                  />
                </Field>
              </div>
            </FieldGroup>
          </FieldGroup>
          <Field>
            <FieldLabel htmlFor={EditPricePlanFormNames.PRICE_PLAN_DESCRIPTION}>
              Price plan description
            </FieldLabel>
            <Textarea
              id={EditPricePlanFormNames.PRICE_PLAN_DESCRIPTION}
              name={EditPricePlanFormNames.PRICE_PLAN_DESCRIPTION}
              defaultValue={plan.pricePlanDescription}
              required
              maxLength={300}
            />
          </Field>
        </FieldSet>
        <Button
          type="submit"
          disabled={isPending}
          className="w-1/3 xl:w-1/4 ml-auto"
        >
          {isPending ? "Updating..." : "Update Price Plan"}
        </Button>
      </FieldGroup>
    </form>
  );
}
