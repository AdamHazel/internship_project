import { EditPricePlanFormNames } from "./constants/edit_price_plan_form_names";
import { AddPricePlanFormNames } from "./constants/add_price_plan_form_names";

export type SimplePricePlanInformation = {
  id: string;
  pricePlanName: string;
  pricePlanDescription: string;
  priceOre: number;
  editable: boolean;
};

export type EditPricePlanFormData = {
  [EditPricePlanFormNames.PRICE_PLAN_ID]: string;
  [EditPricePlanFormNames.PRICE_PLAN_NAME]: string;
  [EditPricePlanFormNames.PRICE_PLAN_PRICE_KR]: number;
  [EditPricePlanFormNames.PRICE_PLAN_PRICE_ORE]: number;
  [EditPricePlanFormNames.PRICE_PLAN_DESCRIPTION]: string;
};

export type AddPricePlanFormData = {
  [AddPricePlanFormNames.PLAN_NAME]: string;
  [AddPricePlanFormNames.PLAN_PRICE_KR]: number;
  [AddPricePlanFormNames.PLAN_PRICE_ORE]: number;
  [AddPricePlanFormNames.PLAN_DESCRIPTION]: string;
};
