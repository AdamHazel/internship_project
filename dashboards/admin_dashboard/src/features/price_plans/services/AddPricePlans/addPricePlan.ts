import { apiPost } from "@/services/api/api_functions";
import type { AddPricePlanFormData } from "../../types";

export default function addPricePlan(
  newPlanData: AddPricePlanFormData
): Promise<void> {
  return apiPost<void>("/PricePlan/add-price-plan", newPlanData);
}
