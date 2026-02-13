import type { EditPricePlanFormData } from "../../types";
import { EditPricePlanFormNames } from "../../constants/edit_price_plan_form_names";

function getEditFormData(
  form: React.FormEvent<HTMLFormElement>
): EditPricePlanFormData {
  const formData = new FormData(form.currentTarget);
  return {
    id: formData.get(EditPricePlanFormNames.PRICE_PLAN_ID) as string,
    name: formData.get(EditPricePlanFormNames.PRICE_PLAN_NAME) as string,
    priceKr: Number(formData.get(EditPricePlanFormNames.PRICE_PLAN_PRICE_KR)),
    priceOre: Number(formData.get(EditPricePlanFormNames.PRICE_PLAN_PRICE_ORE)),
    description: formData.get(
      EditPricePlanFormNames.PRICE_PLAN_DESCRIPTION
    ) as string,
  };
}

export default getEditFormData;
