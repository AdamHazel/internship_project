import type { AddPricePlanFormData } from "../../types";
import { AddPricePlanFormNames } from "../../constants/add_price_plan_form_names";

function getAddFormData(
  form: React.FormEvent<HTMLFormElement>
): AddPricePlanFormData {
  const formData = new FormData(form.currentTarget);
  return {
    name: formData.get(AddPricePlanFormNames.PLAN_NAME) as string,
    priceKr: Number(formData.get(AddPricePlanFormNames.PLAN_PRICE_KR)),
    priceOre: Number(formData.get(AddPricePlanFormNames.PLAN_PRICE_ORE)),
    description: formData.get(AddPricePlanFormNames.PLAN_DESCRIPTION) as string,
  };
}

export default getAddFormData;
